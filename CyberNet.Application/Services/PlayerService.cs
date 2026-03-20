using CyberNet.Application.Interfaces;

namespace CyberNet.Application.Services
{
    public class PlayerService : IPlayerService
    {
        private bool _isPlaying = false;
        private int _currentTrackIndex = 0;
        private readonly List<string> _playlist = new()
        {
            "Chase Atlantic - Holy",
            "Twenty One Pilots - Stressed Out",
            "DPR IAN - Psycho",
            "Tribo da Periferia - Envenenado"
        };

        public bool IsPlaying => _isPlaying;
        public string CurrentTrack => _playlist[_currentTrackIndex];
        public int CurrentTrackIndex => _currentTrackIndex;
        public List<string> Playlist => _playlist.ToList();

        public event Action<bool>? PlayStateChanged;
        public event Action<string>? TrackChanged;

        public void Play()
        {
            _isPlaying = true;
            PlayStateChanged?.Invoke(true);
        }

        public void Pause()
        {
            _isPlaying = false;
            PlayStateChanged?.Invoke(false);
        }

        public void NextTrack()
        {
            _currentTrackIndex = (_currentTrackIndex + 1) % _playlist.Count;
            TrackChanged?.Invoke(CurrentTrack);
        }

        public void PreviousTrack()
        {
            _currentTrackIndex = _currentTrackIndex == 0 ? _playlist.Count - 1 : _currentTrackIndex - 1;
            TrackChanged?.Invoke(CurrentTrack);
        }

        public void SetTrack(int index)
        {
            if (index >= 0 && index < _playlist.Count)
            {
                _currentTrackIndex = index;
                TrackChanged?.Invoke(CurrentTrack);
            }
        }
    }
}
