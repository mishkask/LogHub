namespace LogHub.Mediation;

/// <summary>
/// Сторона конвейера. Считает записи пачки и при достижении предела сообщает посреднику о перегрузке.
/// Импортёра не знает.
/// </summary>
public sealed class LoadMonitor : IColleague
{
    private readonly IPipelineMediator _mediator;
    private readonly int _limit;
    private int _inBatch;

    public LoadMonitor(IPipelineMediator mediator, int limit)
    {
        _mediator = mediator;
        _limit = limit;
        mediator.Register(this);
    }

    public bool IsOverloaded { get; private set; }

    public void Count()
    {
        if (++_inBatch >= _limit && !IsOverloaded)
        {
            IsOverloaded = true;
            _mediator.Notify(this, PipelineSignal.Overloaded);
        }
    }

    /// <summary>Пачка обработана: нагрузка снята, импортёру можно продолжать.</summary>
    public void Relieve()
    {
        _inBatch = 0;
        IsOverloaded = false;
        _mediator.Notify(this, PipelineSignal.Relieved);
    }

    public void Receive(PipelineSignal signal)
    {
    }
}
