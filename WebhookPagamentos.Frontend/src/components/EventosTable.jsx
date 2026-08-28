import './EventosTable.css'

export default function EventosTable({ eventos }) {
  const formatDate = (dateString) => {
    return new Date(dateString).toLocaleDateString('pt-BR', {
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
      hour: '2-digit',
      minute: '2-digit',
      second: '2-digit'
    })
  }

  const formatCurrency = (value) => {
    return new Intl.NumberFormat('pt-BR', {
      style: 'currency',
      currency: 'BRL'
    }).format(value)
  }

  return (
    <div className="table-container">
      <table className="eventos-table">
        <thead>
          <tr>
            <th>ID Transação</th>
            <th>ID Contrato</th>
            <th>Valor</th>
            <th>Data Pagamento</th>
            <th>Status</th>
            <th>Processado</th>
          </tr>
        </thead>
        <tbody>
          {eventos.map((evento) => (
            <tr key={evento.id} className={`status-${evento.status.toLowerCase()}`}>
              <td className="monospace">{evento.id_transacao}</td>
              <td className="monospace">{evento.id_contrato}</td>
              <td className="text-right">{formatCurrency(evento.valor)}</td>
              <td>{formatDate(evento.data_pagamento)}</td>
              <td>
                <span className={`status-badge status-${evento.status.toLowerCase()}`}>
                  {evento.status}
                </span>
              </td>
              <td>
                <span className={`processado-badge ${evento.processado ? 'processed' : 'pending'}`}>
                  {evento.processado ? 'Sim' : 'Não'}
                </span>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
