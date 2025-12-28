let connection;
let currentUsername = '';

$(document).ready(function() {
    $('#loginModal').css('display', 'flex');

    $('#joinBtn').click(function() {
        const username = $('#usernameInput').val().trim();
        if (username) {
            currentUsername = username;
            startConnection();
            $('#loginModal').hide();
            $('#messageInput').prop('disabled', false);
            $('#sendBtn').prop('disabled', false);
        } else {
            alert('Будь ласка, введіть ваше ім\'я');
        }
    });

    $('#usernameInput').keypress(function(e) {
        if (e.which === 13) {
            $('#joinBtn').click();
        }
    });

    $('#messageInput').keypress(function(e) {
        if (e.which === 13) {
            $('#sendBtn').click();
        }
    });

    $('#sendBtn').click(function() {
        sendMessage();
    });
});

function startConnection() {

    connection = new signalR.HubConnectionBuilder()
        .withUrl("/chatHub")
        .withAutomaticReconnect()
        .build();

    connection.on("ReceiveMessage", function(username, message, time) {
        addMessage(username, message, time);
    });

    connection.on("UpdateUserList", function(users) {
        updateUsersList(users);
    });

    connection.on("UserJoined", function(username) {
        if (username !== currentUsername) {
            addSystemMessage(username + ' приєднався до чату');
        }
    });

    connection.on("UserLeft", function(username) {
        addSystemMessage(username + ' покинув чат');
    });

    connection.start()
        .then(function() {
            console.log('Connected to SignalR hub');

            connection.invoke("JoinChat", currentUsername)
                .catch(function(err) {
                    console.error('Error joining chat:', err);
                });

            loadMessageHistory();
        })
        .catch(function(err) {
            console.error('Error connecting to SignalR hub:', err);
            alert('Помилка підключення до сервера');
        });
}

function sendMessage() {
    const message = $('#messageInput').val().trim();
    
    if (message && connection) {
        connection.invoke("SendMessage", currentUsername, message)
            .then(function() {
                $('#messageInput').val('');
            })
            .catch(function(err) {
                console.error('Error sending message:', err);
                alert('Помилка відправки повідомлення');
            });
    }
}

function addMessage(username, message, time) {
    const messageHtml = `
        <div class="message">
            <div>
                <span class="username">${escapeHtml(username)}</span>
                <span class="time">${time}</span>
            </div>
            <div class="text">${escapeHtml(message)}</div>
        </div>
    `;
    
    $('#messagesList').append(messageHtml);
    scrollToBottom();
}

function addSystemMessage(message) {
    const messageHtml = `
        <div class="system-message">${escapeHtml(message)}</div>
    `;
    
    $('#messagesList').append(messageHtml);
    scrollToBottom();
}

function updateUsersList(users) {
    $('#usersList').empty();
    $('#userCount').text(users.length);
    
    users.forEach(function(username) {
        const userHtml = `
            <div class="user-item">
                <div class="online-indicator"></div>
                <span>${escapeHtml(username)}</span>
            </div>
        `;
        $('#usersList').append(userHtml);
    });
}

function loadMessageHistory() {
    $.ajax({
        url: '/api/chat/messages',
        method: 'GET',
        success: function(messages) {
            messages.forEach(function(msg) {
                addMessage(msg.username, msg.text, msg.sentAt);
            });
        },
        error: function(err) {
            console.error('Error loading message history:', err);
        }
    });
}

function scrollToBottom() {
    const messagesContainer = $('#messagesList');
    messagesContainer.scrollTop(messagesContainer[0].scrollHeight);
}

function escapeHtml(text) {
    const map = {
        '&': '&amp;',
        '<': '&lt;',
        '>': '&gt;',
        '"': '&quot;',
        "'": '&#039;'
    };
    return text.replace(/[&<>"']/g, function(m) { return map[m]; });
}
