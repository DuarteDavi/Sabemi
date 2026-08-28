import './Filters.css'

export default function Filters({
  statusFilter,
  contratoFilter,
  onStatusChange,
  onContratoChange,
  onRefresh,
  onReset,
  loading
}) {
  return (
    <div className="filters-container">
      <div className="filters-grid">
        <div className="filter-group">
          <label htmlFor="status">Status</label>
          <select
            id="status"
            value={statusFilter}
            onChange={(e) => onStatusChange(e.target.value)}
            disabled={loading}
          >
            <option value="">Todos</option>
            <option value="Sucesso">Sucesso</option>
            <option value="Erro">Erro</option>
          </select>
        </div>

        <div className="filter-group">
          <label htmlFor="contrato">ID do Contrato</label>
          <input
            id="contrato"
            type="text"
            placeholder="Digite o ID do contrato"
            value={contratoFilter}
            onChange={(e) => onContratoChange(e.target.value)}
            disabled={loading}
          />
        </div>
      </div>

      <div className="filters-actions">
        <button
          onClick={onRefresh}
          disabled={loading}
          className="btn-refresh"
        >
          {loading ? 'Atualizando...' : 'Atualizar'}
        </button>
        <button
          onClick={onReset}
          disabled={loading}
          className="btn-reset"
        >
          Limpar Filtros
        </button>
      </div>
    </div>
  )
}
