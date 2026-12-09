namespace LogHub.Mediation;

public enum PipelineSignal
{
    Overloaded,
    Relieved,
}

/// <summary>Участник взаимодействия. Знает только посредника, но не других участников.</summary>
public interface IColleague
{
    void Receive(PipelineSignal signal);
}

public interface IPipelineMediator
{
    void Register(IColleague colleague);

    void Notify(IColleague sender, PipelineSignal signal);
}
