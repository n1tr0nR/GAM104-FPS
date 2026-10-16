namespace Weapon.Interaction
{
    /// <summary>
    /// Showing if a GameObject or a MonoBehaviour should show
    /// the hands HUD icon when looking at it.
    /// </summary>
    public interface IHaveAHint
    {
        public bool ShouldRender(Weapon weapon);
    }
}