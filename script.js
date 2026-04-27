function addMessage(text, sender) {
    let chatbox = document.getElementById("chatbox");
    let div = document.createElement("div");

    div.classList.add("message", sender === "user" ? "user" : "bot");
    div.innerText = text;

    chatbox.appendChild(div);
    chatbox.scrollTop = chatbox.scrollHeight;
}

async function sendMessage() {
    const inputField = document.getElementById("userInput");
    const input = inputField.value.trim();
    if (!input) return;

    addMessage(input, "user");
    inputField.value = "";

    let chatbox = document.getElementById("chatbox");
    let loading = document.createElement("div");
    loading.classList.add("message", "bot");
    loading.innerText = "Typing...";
    chatbox.appendChild(loading);

    try {
        const response = await fetch("http://localhost:5002/api/chat/send", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
                message: input,
                sessionId: "14254"
            })
        });

        const data = await response.json();

        loading.remove();
        addMessage(data.reply, "bot");

    } catch (error) {
        loading.remove();
        addMessage("Error connecting to server.", "bot");
    }
}

/* 🌗 DARK/LIGHT MODE SWITCH */
document.getElementById("themeBtn").addEventListener("click", () => {
    const body = document.body;

    if (body.classList.contains("dark")) {
        body.classList.replace("dark", "light");
        themeBtn.textContent = "🌙 Dark Mode";
    } else {
        body.classList.replace("light", "dark");
        themeBtn.textContent = "☀️ Light Mode";
    }
});
