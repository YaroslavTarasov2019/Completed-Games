const API_URL = 'http://localhost:5137/api';

export const func = async () => {
  const response = await fetch(`${API_URL}/Admin/func`, {
    method: 'POST',
  });
  if (!response.ok) {
    throw new Error('Ошибка запроса');
  }
  return await response.blob();
};