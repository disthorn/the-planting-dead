namespace Brackeys9
{
    public interface IInteractable
    {
        public bool canInteract { get; set; }

        public void Destroy();

        public void Respawn();

        public void Highlight();

        public void DeHighlight();
    }
}
