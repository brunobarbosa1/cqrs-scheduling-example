using MyScheduling.Application.Filters.Agendamentos;
using MyScheduling.Common.Results;
using MyScheduling.Presentations.Agendamentos;

namespace MyScheduling.Application.Queries.Agendamentos.Interfaces;

public interface IObterAgendamentoPorIdQuery
{
    Task<Result<AgendamentoViewModel>> Handle(
        ObterAgendamentoPorIdFilter filter,
        CancellationToken cancellationToken = default);
}
