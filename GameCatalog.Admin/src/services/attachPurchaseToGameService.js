const API_URL = 'http://localhost:5137/api';


export const AttachPurchaseToGameService = async (data) => {
  const response = await fetch(`${API_URL}/Ownership/attachPurchaseToGame`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(data),
  });
  if (!response.ok) throw new Error('Ошибка запроса');
  return response.json();
};

