const express = require('express');
const { performance } = require('node:perf_hooks');

const app = express();
app.use(express.json());

app.get('/health', (req, res) => {
  res.json({ status: 'ok' });
});

app.post('/training', (req, res) => {
  const start = performance.now();
  const { workerId, workerName, durationSeconds, errors } = req.body || {};
  if (typeof workerId !== 'string' || !workerId.trim() ||
      typeof workerName !== 'string' || !Number.isFinite(durationSeconds) ||
      durationSeconds < 0 || !Number.isSafeInteger(errors) || errors < 0) {
    return res.status(400).json({ message: 'Некоректні дані звіту.' });
  }
  console.log('Інструктаж', { workerId, workerName, durationSeconds, errors });
  res.json({
    success: true,
    message: 'Вітаємо! Інструктаж успішно пройдено.',
    processingTimeMs: performance.now() - start
  });
});

const customers = ['Олександр Петренко', 'Іван Шевченко', 'Олена Коваль', 'Марія Бондар', 'Андрій Мельник'];
const products = ['Іграшковий Джип', 'Іграшкова вантажівка', 'Іграшковий трактор', 'Іграшковий автобус', 'Іграшковий літак'];

function pick(items) {
  return items[Math.floor(Math.random() * items.length)];
}

app.get('/orders/random', (req, res) => {
  res.json({
    customerName: pick(customers),
    productName: pick(products),
    deadlineDays: 1 + Math.floor(Math.random() * 30)
  });
});

app.listen(3000, '127.0.0.1', () => console.log('http://127.0.0.1:3000'));
