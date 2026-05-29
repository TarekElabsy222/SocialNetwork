# 🌐 SocialNet API

> A production-ready Social Network REST API built with ASP.NET Core 9 — built in phases from zero to deployment.

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver)
![JWT](https://img.shields.io/badge/JWT-000000?style=for-the-badge&logo=jsonwebtokens)
![Swagger](https://img.shields.io/badge/Swagger-85EA2D?style=for-the-badge&logo=swagger&logoColor=black)
![Status](https://img.shields.io/badge/Phase-1%20Complete-brightgreen?style=for-the-badge)

---

## 📖 About The Project

SocialNet API is a backend system for a social networking application — think the backend of Facebook or Twitter, built from scratch.

The project follows a **Building in Public** approach. Every phase is a real, working version of the API. Each phase adds more features on top of the previous one until the project is fully production-ready and deployed.

This is **Phase 1** — the foundation. Clean, simple, and easy to understand. No over-engineering. Just a Repository Pattern with clear, readable code.

---

## ✨ Features — Phase 1

### 🔐 Authentication
- Register and login with JWT
- Passwords hashed using BCrypt
- Token valid for 7 days

### 👤 User Profiles
- View and update your bio and profile picture
- Search any user by username or email
- View any user's public profile

### 📝 Posts (Text Only)
- Create, edit, and delete posts
- Feed returns your posts and your friends' posts together
- Pagination on all lists

### 💬 Comments
- Add and delete comments on any post
- Paginated comment list per post

### ❤️ Likes
- Single toggle endpoint — like or unlike in one call

### 👥 Friend System
- Send friend requests
- Accept or decline requests
- View your full friends list
- View sent and received requests

### 🔔 Notifications (Auto-generated)
- When someone likes your post
- When someone comments on your post
- When someone sends you a friend request
- When someone accepts your friend request
- Mark all or single notifications as read
- Unread count endpoint

---

## 🗄️ Database ERD

```mermaid
erDiagram
  USERS {
    int Id PK
    string Username UK
    string Email UK
    string PasswordHash
    string Bio
    string ProfilePictureUrl
    datetime CreatedAt
  }

  POSTS {
    int Id PK
    string Content
    datetime CreatedAt
    datetime UpdatedAt
    int UserId FK
  }

  COMMENTS {
    int Id PK
    string Content
    datetime CreatedAt
    int UserId FK
    int PostId FK
  }

  LIKES {
    int Id PK
    datetime CreatedAt
    int UserId FK
    int PostId FK
  }

  FRIEND_REQUESTS {
    int Id PK
    int Status
    datetime CreatedAt
    datetime RespondedAt
    int SenderId FK
    int ReceiverId FK
  }

  NOTIFICATIONS {
    int Id PK
    string Message
    int Type
    bool IsRead
    datetime CreatedAt
    int RelatedEntityId
    int UserId FK
  }

  USERS ||--o{ POSTS : "writes"
  USERS ||--o{ COMMENTS : "writes"
  USERS ||--o{ LIKES : "gives"
  USERS ||--o{ FRIEND_REQUESTS : "sends"
  USERS ||--o{ FRIEND_REQUESTS : "receives"
  USERS ||--o{ NOTIFICATIONS : "receives"
  POSTS ||--o{ COMMENTS : "has"
  POSTS ||--o{ LIKES : "has"
```
**Relationships:**
- One User → Many Posts
- One User → Many Comments
- One User → Many Likes (unique per user/post)
- One User → Many FriendRequests (as sender or receiver)
- One User → Many Notifications
- One Post → Many Comments
- One Post → Many Likes

---

## 🏗️ Project Structure

```
SocialNetworkApi/
├── Controllers/
│   ├── AuthController.cs
│   ├── ProfileController.cs
│   ├── PostsController.cs
│   ├── CommentsController.cs
│   ├── LikesController.cs
│   ├── FriendsController.cs
│   └── NotificationsController.cs
├── Data/
│   └── AppDbContext.cs
├── DTOs/
│   ├── AuthResponseDto.cs
│   ├── CommentDto.cs
│   ├── CreateCommentDto.cs
│   ├── CreatePostDto.cs
│   ├── FriendRequestDto.cs
│   ├── LoginDto.cs
│   ├── NotificationDto.cs
│   ├── PostDto.cs
│   ├── RegisterDto.cs
│   ├── UpdateProfile.cs
│   └── UserDto.cs
├── Helpers/
│   ├── JwtHelper.cs
│   └── Mapper.cs
├── Migrations/
├── Models/
│   ├── Entities/
│   |   ├── Comment.cs
│   |   ├── FriendRequest.cs
│   |   ├── Like.cs
│   |   ├── Notification.cs
│   |   ├── Post.cs
│   |   └── User.cs
├── Repositories/
│   ├── Interfaces/
│   |   ├── ICommentRepository.cs
│   |   ├── IFriendRequestRepository.cs
│   |   ├── INotificationRepository.cs
│   |   ├── IPostRepository.cs
│   |   └── IUserRepository.cs
│   ├── Implementation/
│   |   ├── CommentRepository.cs
│   |   ├── FriendRequestRepository.cs
│   |   ├── LikeRepository.cs
│   |   ├── PostRepository.cs
│   |   └── UserRepository.cs
├── appsettings.json
└── Program.cs
```

---

## 🛠️ Tech Stack

| Layer | Technology |
|-------|-----------|
| Framework | ASP.NET Core 9 |
| Language | C# 12 |
| ORM | Entity Framework Core 9 |
| Database | SQL Server |
| Authentication | JWT Bearer Tokens |
| Password Hashing | BCrypt.Net |
| API Docs | Swagger / Swashbuckle |
| Architecture | Repository Pattern |

---

## 🔌 API Endpoints

### Auth
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/register` | Register new user |
| POST | `/api/auth/login` | Login and get token |

### Profile
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/profile/me` | Get my profile |
| PUT | `/api/profile/me` | Update my profile |
| GET | `/api/profile/{id}` | Get any user profile |
| GET | `/api/profile/search?q=` | Search users |

### Posts
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/posts/feed` | Get feed |
| GET | `/api/posts/user/{userId}` | Get user's posts |
| GET | `/api/posts/{id}` | Get single post |
| POST | `/api/posts` | Create post |
| PUT | `/api/posts/{id}` | Update post |
| DELETE | `/api/posts/{id}` | Delete post |

### Comments
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/posts/{postId}/comments` | Get comments |
| POST | `/api/posts/{postId}/comments` | Add comment |
| DELETE | `/api/posts/{postId}/comments/{id}` | Delete comment |

### Likes
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/posts/{postId}/likes` | Toggle like/unlike |

### Friends
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/friends` | Get friends list |
| GET | `/api/friends/requests/received` | Pending received requests |
| GET | `/api/friends/requests/sent` | Sent requests |
| POST | `/api/friends/requests/{receiverId}` | Send friend request |
| PUT | `/api/friends/requests/{requestId}` | Accept or decline |

### Notifications
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/notifications` | Get all notifications |
| GET | `/api/notifications/unread-count` | Get unread count |
| PUT | `/api/notifications/mark-all-read` | Mark all as read |
| PUT | `/api/notifications/{id}/read` | Mark one as read |

---

## 🚀 Getting Started

### Prerequisites
- .NET 9 SDK
- SQL Server (LocalDB, Express, or full)

### Installation

1. Clone the repo
```bash
git clone https://github.com/TarekElabsy222/SocialNetwork/-api.git
cd SocialNetwork-api
```

2. Update the connection string in `appsettings.json`
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=SocialNetworkDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

3. Update the JWT secret key
```json
"Jwt": {
  "Key": "YourSuperSecretKeyChangeThisInProduction!123"
}
```

4. Apply migrations and run
```bash
dotnet ef database update
dotnet run
```

5. Open Swagger UI at `https://localhost:(port-number)/swagger`

---

## 🔑 How Authentication Works

1. Call `/api/auth/register` or `/api/auth/login`
2. Copy the token from the response
3. Add it to every request header:
```
Authorization: Bearer <your_token>
```

---

## 🗺️ Roadmap

### ✅ Phase 1 — Foundation (Current)
- JWT Authentication
- User Profiles
- Text Posts + Feed
- Comments and Likes
- Friend System
- Auto Notifications

### 🔜 Phase 2 — Features + Architecture
1. Migrate to Clean Architecture
2. Image and media uploads on posts
3. Share and repost feature
4. Direct messages between users
5. Real-time notifications with SignalR
6. Refresh tokens
7. Unit tests on repositories
8. Dockerize the whole project

### 🔮 Phase 3 — Production Ready
- CI/CD pipeline
- Cloud deployment (Azure / AWS)
- Rate limiting and caching
- Performance optimization
- Monitoring and logging

---

## 🤝 Contributing

This project is part of a **Building in Public** series. Feel free to open issues, suggest features, or submit pull requests. Every phase is tagged so you can see the evolution of the codebase.

---

## 📄 License

Distributed under the MIT License.

---

> Built with the mindset: start simple, improve step by step, ship at every phase.
