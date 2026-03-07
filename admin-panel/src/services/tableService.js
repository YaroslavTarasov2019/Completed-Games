const API_URL = 'http://localhost:5137/api';

export const getTableDataCropped = async (data) => {
  const response = await fetch(`${API_URL}/Table/getCropped`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(data),
  });
  if (!response.ok) throw new Error('Ошибка запроса');
  return response.json();
};

export const getTableData = async (data) => {
  const response = await fetch(`${API_URL}/Table/get`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(data),
  });
  if (!response.ok) throw new Error('Ошибка запроса');
  return response.json();
};

export const submitNewTableData = async (data) => {
  const response = await fetch(`${API_URL}/Table/submitNewTableData`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(data),
  });
  if (!response.ok) throw new Error('Ошибка запроса');
  return response.json();
};

export const getOwnershipData = async (data) => {
  const response = await fetch(`${API_URL}/Ownership/get`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(data),
  });
  if (!response.ok) throw new Error('Ошибка запроса');
  return response.json();
};
