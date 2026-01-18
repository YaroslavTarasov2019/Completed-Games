import Header from './components/Header/Header';
import DBControlPanelPage from './pages/DBControlPanelPage/DBControlPanelPage';
import FormPage from './pages/FormPage/FormPage';
import ShowTablesPage from './pages/ShowTablesPage/ShowTablesPage';
import OwnershipPage from './pages/OwnershipPage/OwnershipPage';
import { BrowserRouter, Routes, Route } from "react-router-dom";


export default function App() {
  return (
    <div>
      <BrowserRouter>
        <Header />

        <br></br>
        <br></br>

        <Routes>
          <Route path="/db-control-panel" element={<DBControlPanelPage />} />
          <Route path="/show-tables" element={<ShowTablesPage />} />
          <Route path="/form" element={<FormPage />} />
          <Route path="/ownership" element={<OwnershipPage />} />
        </Routes>
      </BrowserRouter>
    </div>
  );
}
