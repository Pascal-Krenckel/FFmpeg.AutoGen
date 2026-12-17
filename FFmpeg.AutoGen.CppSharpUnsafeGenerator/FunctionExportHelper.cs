using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text;

namespace FFmpeg.AutoGen.CppSharpUnsafeGenerator;

internal static class FunctionExportHelper
{
    public static IEnumerable<FunctionExport> LoadFunctionExports(string path)
    {
        var libraries = new List<(string Path, string Name, int Version)>();

        foreach (string libraryPath in Directory.EnumerateFiles(path, "*.dll"))
        {
            string libraryFullName = Path.GetFileNameWithoutExtension(libraryPath);
            string[] libraryNameParts = libraryFullName.Split('-');

            // Only FFmpeg libraries are named <name>-<major version>.dll; skip anything else
            // that happens to be in the folder (for example a dependency DLL).
            if (libraryNameParts.Length != 2 || !int.TryParse(libraryNameParts[1], out int libraryVersion))
            {
                Console.WriteLine($"Skipping '{Path.GetFileName(libraryPath)}': not named <library>-<version>.dll.");
                continue;
            }

            libraries.Add((libraryPath, libraryNameParts[0], libraryVersion));
        }

        // The folder can hold more than one major version of a library, for example avcodec-62.dll left
        // over next to avcodec-63.dll after an update. Each library must map to one version, so use the newest.
        foreach (var versions in libraries.GroupBy(l => l.Name, StringComparer.OrdinalIgnoreCase))
        {
            var newest = versions.OrderByDescending(l => l.Version).First();
            foreach (var older in versions.Where(l => l.Version != newest.Version))
                Console.WriteLine($"Skipping '{Path.GetFileName(older.Path)}': '{Path.GetFileName(newest.Path)}' is newer.");

            foreach (string export in GetExports(newest.Path))
                yield return new FunctionExport { LibraryName = newest.Name, LibraryVersion = newest.Version, Name = export };
        }
    }

    /// <summary>
    ///     Reads the names in the export table of a PE (Windows DLL) file.
    ///     Uses only managed code, so it works on every OS and needs no dbghelp.dll.
    /// </summary>
    internal static IEnumerable<string> GetExports(string library)
    {
        using FileStream stream = File.OpenRead(library);
        using var reader = new PEReader(stream);

        PEHeader header = reader.PEHeaders.PEHeader ?? throw new InvalidOperationException($"'{library}' has no PE header.");
        DirectoryEntry exportDirectory = header.ExportTableDirectory;
        if (exportDirectory.RelativeVirtualAddress == 0 || exportDirectory.Size == 0)
            return [];

        PEMemoryBlock exportBlock = reader.GetSectionData(exportDirectory.RelativeVirtualAddress);
        BlobReader exportTable = exportBlock.GetReader();

        // IMAGE_EXPORT_DIRECTORY: NumberOfNames at offset 24, AddressOfNames at offset 32.
        exportTable.Offset = 24;
        int numberOfNames = exportTable.ReadInt32();
        exportTable.Offset = 32;
        int addressOfNames = exportTable.ReadInt32();

        BlobReader nameTable = reader.GetSectionData(addressOfNames).GetReader();
        var exports = new List<string>(numberOfNames);
        for (var i = 0; i < numberOfNames; i++)
        {
            int nameRva = nameTable.ReadInt32();
            exports.Add(ReadAsciiZ(reader, nameRva));
        }

        return exports;
    }

    private static unsafe string ReadAsciiZ(PEReader reader, int rva)
    {
        PEMemoryBlock block = reader.GetSectionData(rva);
        byte* start = block.Pointer;
        var length = 0;
        while (length < block.Length && start[length] != 0)
            length++;
        return Encoding.ASCII.GetString(start, length);
    }
}
