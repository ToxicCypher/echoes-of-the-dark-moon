public interface IHeroState
{
    void EnterState(Hero hero);
    void UpdateState(Hero hero);
    void ExitState(Hero hero);
}