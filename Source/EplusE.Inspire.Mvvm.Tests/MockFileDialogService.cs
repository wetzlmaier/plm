using System.Collections.Generic;
using EplusE.Inspire.Mvvm.Service;

namespace EplusE.Inspire.Mvvm.Tests
{
    public class MockFileDialogService : IFileDialogService
    {
        public object Owner { get; set; }
        public IEnumerable<FileType> FileTypes { get; set; }
        public FileType DefaultFileType { get; set; }
        public string DefaultFileName { get; set; }
        public FileDialogResult DialogResult { get; set; }

        public FileDialogResult ShowOpenFileDialog(object owner, IEnumerable<FileType> fileTypes, FileType defaultFileType, string defaultFileName)
        {
            Owner = owner;
            FileTypes = fileTypes;
            DefaultFileType = defaultFileType;
            DefaultFileName = defaultFileName;

            return DialogResult;
        }

        public FileDialogResult ShowSaveFileDialog(object owner, IEnumerable<FileType> fileTypes, FileType defaultFileType, string defaultFileName)
        {
            Owner = owner;
            FileTypes = fileTypes;
            DefaultFileType = defaultFileType;
            DefaultFileName = defaultFileName;

            return DialogResult;
        }
    }
}
