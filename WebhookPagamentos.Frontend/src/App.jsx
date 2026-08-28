import { useState, useEffect } from 'react'
import './App.css'
import EventosTable from './components/EventosTable'
import Filters from './components/Filters'

function App() {
  const [eventos, setEventos] = useState([])
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState(null)
  const [statusFilter, setStatusFilter] = useState('')
  const [contratoFilter, setContratoFilter] = useState('')

  const apiUrl = import.meta.env.VITE_API_URL || 'http://localhost:5132'

  const fetchEventos = async () => {
    setLoading(true)
    setError(null)
    try {
      let url = `${apiUrl}/api/webhooks/eventos`

      if (statusFilter) {
        url = `${apiUrl}/api/webhooks/eventos/filtrar?status=${encodeURIComponent(statusFilter)}`
      } else if (contratoFilter) {
        url = `${apiUrl}/api/webhooks/eventos/filtrar?idContrato=${encodeURIComponent(contratoFilter)}`
      }

      const response = await fetch(url)
      if (!response.ok) throw new Error(`HTTP ${response.status}`)
      const data = await response.json()
      setEventos(Array.isArray(data) ? data : [])
    } catch (err) {
      setError(err.message)
      setEventos([])
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    fetchEventos()
  }, [statusFilter, contratoFilter])

  const handleReset = () => {
    setStatusFilter('')
    setContratoFilter('')
  }

  return (
    <div className="app-container">
      <header className="app-header">
        <h1>Dashboard de Webhooks de Pagamento</h1>
        <p>Monitoramento de eventos de pagamento</p>
      </header>

      <main className="app-main">
        <Filters
          statusFilter={statusFilter}
          contratoFilter={contratoFilter}
          onStatusChange={setStatusFilter}
          onContratoChange={setContratoFilter}
          onRefresh={fetchEventos}
          onReset={handleReset}
          loading={loading}
        />

        {error && <div className="error-message">Erro: {error}</div>}

        {loading && <div className="loading-message">Carregando...</div>}

        {!loading && !error && eventos.length === 0 && (
          <div className="empty-message">Nenhum evento encontrado</div>
        )}

        {!loading && !error && eventos.length > 0 && (
          <EventosTable eventos={eventos} />
        )}
      </main>
    </div>
  )
}

export default App
