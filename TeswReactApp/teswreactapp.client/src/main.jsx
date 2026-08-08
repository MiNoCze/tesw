import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import './index.css'
import ImportProdejnichDatPage from './pages/ImportProdejnichDatPage'

createRoot(document.getElementById('root')).render(
    <StrictMode>
        <ImportProdejnichDatPage />
    </StrictMode>,
)
