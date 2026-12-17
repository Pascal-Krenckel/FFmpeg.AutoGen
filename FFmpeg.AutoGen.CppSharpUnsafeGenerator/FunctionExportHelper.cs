using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text;

namespace FFmpeg.AutoGen.CppSharpUnsafeGenerator;

internal static class FunctionExportHelper
{
    public static IEnumerable<FunctionExport> LoadFunctionExports(string path)
    {
        IEnumerable<string> libraries = Directory.EnumerateFiles(path, "*.dll");

        foreach (string libraryPath in libraries)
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

            string libraryName = libraryNameParts[0];

            foreach (string export in GetExports(libraryPath))
                yield return new FunctionExport { LibraryName = libraryName, LibraryVersion = libraryVersion, Name = export };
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
