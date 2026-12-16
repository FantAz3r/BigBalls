public interface ILootModifierService
{
    float GetValueMultiplier ();
    void Register (ILootModifier modifier);
    void Unregister (ILootModifier modifier);
}
