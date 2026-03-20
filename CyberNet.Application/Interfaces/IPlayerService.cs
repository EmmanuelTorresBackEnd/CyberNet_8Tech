namespace CyberNet.Application.Interfaces
{
    public interface IPlayerService
    {
        bool IsPlaying { get; }
        string CurrentTrack { get; }
        int CurrentTrackIndex { get; }
        List<string> Playlist { get; }
        
        event Action<bool>? PlayStateChanged;
        event Action<string>? TrackChanged;
        
        void Play();
        void Pause();
        void NextTrack();
        void PreviousTrack();
        void SetTrack(int index);
    }
}
