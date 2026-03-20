namespace CyberNet.Application.Services
{
    public interface IRadioService
    {
        bool IsPlaying { get; }
        string CurrentTrack { get; }
        event Action<bool>? PlayStateChanged;
        event Action<string>? TrackChanged;
        
        void Play();
        void Pause();
        void SetTrack(string track);
    }

    public class RadioService : IRadioService
    {
        private bool _isPlaying = false;
        private string _currentTrack = "";
        
        public bool IsPlaying => _isPlaying;
        public string CurrentTrack => _currentTrack;
        
        public event Action<bool>? PlayStateChanged;
        public event Action<string>? TrackChanged;
        
        public void Play()
        {
            _isPlaying = true;
            PlayStateChanged?.Invoke(_isPlaying);
        }
        
        public void Pause()
        {
            _isPlaying = false;
            PlayStateChanged?.Invoke(_isPlaying);
        }
        
        public void SetTrack(string track)
        {
            _currentTrack = track;
            TrackChanged?.Invoke(_currentTrack);
        }
    }
}
