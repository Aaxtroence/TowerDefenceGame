public interface IBuffable
{
    void ApplyAura(AuraData aura, object source);
    void RemoveAura(AuraData aura, object source);
}
