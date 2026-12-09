namespace LogHub.Mediation;

/// <summary>Передаёт сигнал каждому участнику, кроме отправителя. Правила взаимодействия живут здесь.</summary>
public sealed class PipelineMediator : IPipelineMediator
{
    private readonly List<IColleague> _colleagues = [];

    public void Register(IColleague colleague) => _colleagues.Add(colleague);

    public void Notify(IColleague sender, PipelineSignal signal)
    {
        foreach (var colleague in _colleagues.Where(colleague => colleague != sender))
        {
            colleague.Receive(signal);
        }
    }
}
