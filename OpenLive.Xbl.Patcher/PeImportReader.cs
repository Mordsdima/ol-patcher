namespace OpenLive.Xbl.Patcher;

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

// some gemini sloop ahh
public class PeImportReader
{
    private struct SectionHeader
    {
        public uint VirtualSize;
        public uint VirtualAddress;
        public uint SizeOfRawData;
        public uint PointerToRawData;
    }

    public static List<string> GetImportedDlls(string filePath)
    {
        var dlls = new List<string>();

        using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
        using var reader = new BinaryReader(fs);
        if (reader.ReadUInt16() != 0x5A4D) return dlls;
        fs.Seek(0x3C, SeekOrigin.Begin);
        var peOffset = reader.ReadUInt32();
        // check pe header
        fs.Seek(peOffset, SeekOrigin.Begin);
        if (reader.ReadUInt32() != 0x00004550) return dlls;
        // coff
        fs.Seek(2, SeekOrigin.Current);
        var numberOfSections = reader.ReadUInt16();
        fs.Seek(12, SeekOrigin.Current);
        var sizeOfOptionalHeader = reader.ReadUInt16();
        fs.Seek(2, SeekOrigin.Current);
        // we need optional headrs
        var optionalHeaderStart = fs.Position;
        if (reader.ReadUInt16() != 0x10B) return dlls; // exit if not x86 (32-bit)

        fs.Seek(optionalHeaderStart + 104, SeekOrigin.Begin);
        var importTableRva = reader.ReadUInt32();
        if (importTableRva == 0) return dlls;

        // read & convert rva -> thing
        fs.Seek(optionalHeaderStart + sizeOfOptionalHeader, SeekOrigin.Begin);
        var sections = new SectionHeader[numberOfSections];
        for (var i = 0; i < numberOfSections; i++)
        {
            fs.Seek(8, SeekOrigin.Current);
            sections[i].VirtualSize = reader.ReadUInt32();
            sections[i].VirtualAddress = reader.ReadUInt32();
            sections[i].SizeOfRawData = reader.ReadUInt32();
            sections[i].PointerToRawData = reader.ReadUInt32();
            fs.Seek(16, SeekOrigin.Current);
        }

        var importTableOffset = RvaToOffset(importTableRva, sections);
        if (importTableOffset == 0) return dlls;
            
        for (var offset = importTableOffset; ; offset += 20)
        {
            fs.Seek(offset + 12, SeekOrigin.Begin); // jump to name rva
            var nameRva = reader.ReadUInt32();
            if (nameRva == 0) break;

            var nameOffset = RvaToOffset(nameRva, sections);
            if (nameOffset == 0)
                continue;
            fs.Seek(nameOffset, SeekOrigin.Begin);
            dlls.Add(ReadNullTerminatedString(reader));
        }

        return dlls;
    }

    private static uint RvaToOffset(uint rva, SectionHeader[] sections)
    {
        foreach (var sec in sections)
        {
            var size = Math.Max(sec.VirtualSize, sec.SizeOfRawData);
            if (rva >= sec.VirtualAddress && rva < sec.VirtualAddress + size)
                return rva - sec.VirtualAddress + sec.PointerToRawData;
        }
        return 0;
    }

    private static string ReadNullTerminatedString(BinaryReader reader)
    {
        var sb = new StringBuilder();
        byte b;
        while ((b = reader.ReadByte()) != 0)
            sb.Append((char)b);
        return sb.ToString();
    }
}
