const express = require('express');
const cors = require('cors');
const app = express();
app.use(cors());
app.use(express.json());

let connaissance = 0;

// Route pour lire le niveau de connaissance
app.get('/connaissance', (req, res) => {
    res.json({ connaissance });
});

// Route pour mettre à jour le niveau de connaissance
app.post('/connaissance', (req, res) => {
    connaissance = req.body.connaissance;
    res.json({ success: true, connaissance });
});

app.listen(3000, () => console.log('Serveur en écoute sur http://localhost:3000'));
