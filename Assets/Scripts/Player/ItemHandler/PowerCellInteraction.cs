namespace Player.ItemHandler
{
    public class PowerCellInteraction : ItemInteraction
    {
        public override InteractionResult Interact(Weapon.Weapon weapon)
        {
            weapon.Bump();
            return base.Interact(weapon);
        }
    }
}