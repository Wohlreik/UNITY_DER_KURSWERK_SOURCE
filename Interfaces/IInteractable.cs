namespace Interfaces {
    public interface IInteractable {
        public void Interact(Player.PlayerLogic player);
        
        public string GetDescription();
    }
}