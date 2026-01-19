using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace LocalDevAssetsManager.Models
{
    public class ManagedFolder : INotifyPropertyChanged
    {
        public string Path { get; set; } = string.Empty;
        
        private long _cachedSize;
        public long CachedSize 
        { 
            get => _cachedSize; 
            set { _cachedSize = value; OnPropertyChanged(); } 
        }
        
        public DateTime LastScanTime { get; set; } = DateTime.MinValue;

        [JsonIgnore]
        public string Name => System.IO.Path.GetFileName(Path);

        private bool _isSelected;
        [JsonIgnore]
        public bool IsSelected 
        { 
            get => _isSelected; 
            set { _isSelected = value; OnPropertyChanged(); } 
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
