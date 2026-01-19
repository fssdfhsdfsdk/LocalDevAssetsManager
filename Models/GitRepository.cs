using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace LocalDevAssetsManager.Models
{
    public class GitRepository : INotifyPropertyChanged
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string LocalPath { get; set; } = string.Empty;
        public string RemoteUrl { get; set; } = string.Empty;
        public DateTime LastAccessTime { get; set; } = DateTime.MinValue;
        
        private bool _isMissing;
        [JsonIgnore]
        public bool IsMissing 
        { 
            get => _isMissing; 
            set { _isMissing = value; OnPropertyChanged(); } 
        }
        
        [JsonIgnore]
        public string Name => System.IO.Path.GetFileName(LocalPath);

        private bool _isSelected;
        [JsonIgnore]
        public bool IsSelected 
        { 
            get => _isSelected; 
            set { _isSelected = value; OnPropertyChanged(); } 
        }

        private string _status = "Unknown";
        [JsonIgnore]
        public string Status 
        { 
            get => _status; 
            set { _status = value; OnPropertyChanged(); } 
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
