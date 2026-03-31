<!DOCTYPE html>
<html lang="pt-br">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Foco na Melhora</title>

  <link rel="manifest" href="manifest.json">
  <meta name="theme-color" content="#4CAF50">

  <style>
    body {
      font-family: Arial;
      text-align: center;
      padding: 20px;
      background: linear-gradient(#4CAF50, #2196F3);
      color: white;
    }
    .box {
      background: rgba(255,255,255,0.2);
      padding: 20px;
      border-radius: 20px;
      margin: 20px 0;
    }
    button {
      padding: 15px;
      font-size: 16px;
      border: none;
      border-radius: 10px;
      background: #0f5132;
      color: white;
    }
  </style>
</head>

<body>

<h1>Foco na Melhora</h1>

<div class="box">
  <h2 id="tempo"></h2>
</div>

<div class="box">
  <p id="mensagem"></p>
</div>

<button onclick="crise()">Tô com vontade agora</button>

<script>
let inicio = localStorage.getItem("inicio");

if (!inicio) {
  inicio = new Date();
  localStorage.setItem("inicio", inicio);
} else {
  inicio = new Date(inicio);
}

function atualizar() {
  let agora = new Date();
  let diff = Math.floor((agora - inicio) / 1000);

  let horas = Math.floor(diff / 3600);
  let dias = Math.floor(horas / 24);

  document.getElementById("tempo").innerText =
    dias + " dias e " + (horas % 24) + "h";

  let msg = "Você começou!";

  if (horas >= 24) msg = "Seu corpo já começou a se recuperar!";
  if (horas >= 72) msg = "A nicotina já saiu do seu corpo!";
  if (dias >= 7) msg = "Sua respiração melhorou muito!";
  if (dias >= 30) msg = "Seu corpo está muito mais saudável!";

  document.getElementById("mensagem").innerText = msg;
}

function crise() {
  alert("Respire fundo... a vontade vai passar!");
}

setInterval(atualizar, 1000);
</script>

</body>
</html>