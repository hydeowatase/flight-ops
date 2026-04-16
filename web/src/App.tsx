import { Routes, Route, Navigate } from 'react-router-dom'
import { Layout } from './components/Layout'
import { FlightListPage } from './pages/FlightListPage'
import { FlightFormPage } from './pages/FlightFormPage'
import { ReportPage } from './pages/ReportPage'

function App() {
  return (
    <Layout>
      <Routes>
        <Route path="/" element={<Navigate to="/flights" replace />} />
        <Route path="/flights" element={<FlightListPage />} />
        <Route path="/flights/new" element={<FlightFormPage />} />
        <Route path="/flights/:id/edit" element={<FlightFormPage />} />
        <Route path="/report" element={<ReportPage />} />
      </Routes>
    </Layout>
  )
}

export default App
