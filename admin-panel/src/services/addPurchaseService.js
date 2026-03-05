const API_URL = 'http://localhost:5137/api';


export const addPurchaseService = async (data) => {
  const response = await fetch(`${API_URL}/Ownership/addPurchaseService`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(data),
  });
  if (!response.ok) throw new Error('Ошибка запроса');
  return response.json();
};

