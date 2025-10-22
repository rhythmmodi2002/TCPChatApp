TCP Chat Application

This project is a TCP-based chat system consisting of a server and a CLI client. It enables real-time messaging between multiple users connected through a socket-based communication system.

 Features:-

- User authentication with username & password

- Direct messages (DM) between users

- Multi-user messaging (MULTI)

- Broadcast messages to all online users

- Real-time server metrics

- Concurrent client handling


Sample Login Credentials
Username	Password
user1		pass1
user2		pass2
user3		pass3

How to Run
1. Start the Server

Run the server first. It listens on:

IP Address: 127.0.0.1
Port: 5000


The server prints metrics every 10 seconds and keeps an audit log of all messages.

Sample Server Output:

[METRICS] Online=2
[14:04:57] user2 -> user1 [DM] (40 bytes, 9 ms, total 1)
[14:07:10] user3 -> user1,user2 [MULTI] (60 bytes, 6 ms, total 2)
[14:07:50] user1 -> ALL [BROADCAST] (43 bytes, 7 ms, total 3)

2. Start Clients

Open a new terminal window for each client session.
Use one of the sample credentials to log in:

Username: user1
Password: pass1

Chat Commands
Command Format	Description

dm <username> <message>			Send a direct message to a user

multi <user1,user2,...> <message>	Send a message to multiple users

broadcast <message>			Send a message to all online users
