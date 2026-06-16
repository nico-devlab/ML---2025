const API_URL = "https://localhost:7125/api/ia";
let ultimaAnaliseId = null;

async function analisar() {
    const editor = document.getElementById('editor');
    let code = editor.innerText.trim();
    const lang = document.getElementById('lang').value;
    const resultadoDiv = document.getElementById('resultado');
    const feedbackContainer = document.getElementById('feedback-container');

    resultadoDiv.innerHTML = "A IA está processando seu código relacional...";
    feedbackContainer.style.display = "none"; 

    try {
        const response = await fetch(`${API_URL}/analisar`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ codigo: code, linguagem: lang })
        });

        const data = await response.json();
        ultimaAnaliseId = data.analiseId;

        if (data.erros.length === 0) {
            resultadoDiv.innerHTML = `<span style="color: #10b981;">✔ Excelente! Seu código cumpre as diretrizes do slide.</span>`;
        } else {
            let html = `<p style="color: #ef4444;">Correções sugeridas com base no material:</p><ul>`;
            data.erros.forEach(e => { html += `<li>${e}</li>`; });
            html += "</ul>";
            resultadoDiv.innerHTML = html;
        }

        feedbackContainer.style.display = "block";
        carregarHistorico();
    } catch (err) {
        resultadoDiv.innerHTML = `<p>Falha ao conectar com o servidor da IA</p>`;
        console.error(err);
    }
}

async function enviarFeedback(gostou) {
    if (!ultimaAnaliseId) return;

    try {
        await fetch(`${API_URL}/feedback`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ analiseId: ultimaAnaliseId, gostou: gostou })
        });
        alert("Obrigado pelo retorno acadêmico!");
        document.getElementById('feedback-container').style.display = "none";
    } catch (err) {
        console.error("Erro no feedback:", err);
    }
}

async function carregarHistorico() {
    const historico = document.getElementById("historico");
    try {
        const response = await fetch(`${API_URL}/historico`);
        const data = await response.json();
        historico.innerHTML = "";
        
        data.forEach(item => {
            historico.innerHTML += `
                <div class="card">
                    <strong>Linguagem avaliada:</strong> ${item.linguagem} <br>
                    <strong>Código do Estudante:</strong> <pre style="background:#0f172a; padding:8px; border-radius:5px;"><code>${item.codigo}</code></pre>
                    <strong>Resultado da Correção:</strong> ${item.resultado}
                </div>
            `;
        });
    } catch (err) {
        console.error("Erro carregando histórico:", err);
    }
}

carregarHistorico();