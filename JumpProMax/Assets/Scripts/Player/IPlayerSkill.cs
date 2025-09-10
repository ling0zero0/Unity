namespace Player
{
    public interface IPlayerSkill
    {
        string Name { get; }
        bool IsUnlocked { get; set; }
        bool IsActive { get; set; }
        
        void Initialize(PlayerMovement player);
        void Update();
        void FixedUpdate();
        void OnActivate();
        void OnDeactivate();

        void Unlock();
        void Lock();
    }
}