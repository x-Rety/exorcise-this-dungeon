namespace ExorciseThisDungeon.Common
{
    public interface IRestartCondition
    {
        event System.Action ConditionMet;

        bool IsMet { get; }
    }
}
