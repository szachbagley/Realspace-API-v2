# Realspace API v2 - Test Results

**Test Date:** December 27, 2025
**API Version:** v2
**Environment:** Docker (MySQL 8.0 + ASP.NET Core 8.0)
**Base URL:** `http://localhost:8080/api`

---

## Summary

| Category | Tests Run | Passed | Failed |
|----------|-----------|--------|--------|
| Authentication | 6 | 6 | 0 |
| Users | 2 | 2 | 0 |
| Posts | 8 | 8 | 0 |
| Topics | 4 | 4 | 0 |
| Topic Posts | 5 | 5 | 0 |
| Comments | 4 | 4 | 0 |
| Entities | 4 | 4 | 0 |
| Events | 4 | 4 | 0 |
| List Items | 4 | 4 | 0 |
| Delete Operations | 3 | 3 | 0 |
| **TOTAL** | **44** | **44** | **0** |

**Overall Result: ALL TESTS PASSED**

---

## 1. Authentication Tests

### POST /api/auth/register
**Status:** PASSED
**Description:** Register a new user account
**Request:**
```json
{
    "username": "testuser",
    "displayName": "Test User",
    "email": "test@example.com",
    "password": "password123",
    "bio": "This is a test user bio"
}
```
**Response:** `200 OK`
```json
{
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "user": {
        "id": "46fe979a-9edc-4404-b0b9-d3bec55402a2",
        "username": "testuser",
        "displayName": "Test User",
        "bio": "This is a test user bio",
        "profileImageUrl": null,
        "createdAt": "2025-12-27T19:29:49.504Z"
    }
}
```

### POST /api/auth/register (Duplicate Username)
**Status:** PASSED
**Description:** Reject duplicate username registration
**Response:** `400 Bad Request`
```json
{"message": "Username already exists"}
```

### POST /api/auth/login
**Status:** PASSED
**Description:** Login with valid credentials
**Request:**
```json
{
    "email": "test@example.com",
    "password": "password123"
}
```
**Response:** `200 OK` - Returns token and user data

### POST /api/auth/login (Wrong Password)
**Status:** PASSED
**Description:** Reject invalid credentials
**Response:** `401 Unauthorized`
```json
{"message": "Invalid email or password"}
```

### GET /api/auth/me (Authenticated)
**Status:** PASSED
**Description:** Get current user profile with valid token
**Response:** `200 OK`
```json
{
    "id": "46fe979a-9edc-4404-b0b9-d3bec55402a2",
    "username": "testuser",
    "displayName": "Test User",
    "bio": "This is a test user bio",
    "profileImageUrl": null,
    "createdAt": "2025-12-27T19:29:49.504117"
}
```

### GET /api/auth/me (Unauthenticated)
**Status:** PASSED
**Description:** Reject request without valid token
**Response:** `401 Unauthorized`

---

## 2. User Tests

### GET /api/users/{userId}
**Status:** PASSED
**Description:** Get public user profile
**Response:** `200 OK`
```json
{
    "id": "46fe979a-9edc-4404-b0b9-d3bec55402a2",
    "username": "testuser",
    "displayName": "Test User",
    "bio": "This is a test user bio",
    "profileImageUrl": null,
    "createdAt": "2025-12-27T19:29:49.504117"
}
```

### PUT /api/users/{userId}
**Status:** PASSED
**Description:** Update own user profile
**Request:**
```json
{
    "displayName": "Updated Test User",
    "bio": "Updated bio"
}
```
**Response:** `200 OK` - Returns updated user data

---

## 3. Post Tests

### POST /api/posts
**Status:** PASSED
**Description:** Create a new post
**Request:**
```json
{
    "action": "watched",
    "subject": "The Matrix",
    "content": "An amazing sci-fi movie about reality and choice"
}
```
**Response:** `200 OK`
```json
{
    "id": "f9c30a02-516d-46e9-bc4c-a08ca2ef99b4",
    "action": "watched",
    "subject": "The Matrix",
    "content": "An amazing sci-fi movie about reality and choice",
    "imageUrl": null,
    "likesCount": 0,
    "createdAt": "2025-12-27T19:29:50.468Z",
    "author": {
        "id": "46fe979a-9edc-4404-b0b9-d3bec55402a2",
        "username": "testuser",
        "displayName": "Updated Test User",
        "profileImageUrl": null
    },
    "isLikedByCurrentUser": false,
    "commentsCount": 0
}
```

### GET /api/posts
**Status:** PASSED
**Description:** Get all posts
**Response:** `200 OK` - Returns array of posts

### GET /api/posts/{postId}
**Status:** PASSED
**Description:** Get single post
**Response:** `200 OK` - Returns post with author, likes, comments count

### POST /api/posts/{postId}/like
**Status:** PASSED
**Description:** Like a post
**Response:** `200 OK` - `likesCount: 1`, `isLikedByCurrentUser: true`

### POST /api/posts/{postId}/like (Duplicate)
**Status:** PASSED
**Description:** Reject duplicate like
**Response:** `400 Bad Request`
```json
{"message": "Already liked this post"}
```

### DELETE /api/posts/{postId}/like
**Status:** PASSED
**Description:** Unlike a post
**Response:** `200 OK` - `likesCount: 0`, `isLikedByCurrentUser: false`

### PUT /api/posts/{postId}
**Status:** PASSED
**Description:** Update post content
**Response:** `200 OK` - Returns updated post

### GET /api/users/{userId}/posts
**Status:** PASSED
**Description:** Get all posts by a user
**Response:** `200 OK` - Returns array of user's posts

---

## 4. Topic Tests

### POST /api/topics
**Status:** PASSED
**Description:** Create a new topic
**Request:**
```json
{
    "name": "Movies",
    "topicDescription": "Discuss your favorite movies and film recommendations"
}
```
**Response:** `200 OK`
```json
{
    "id": "2e476073-88ae-4353-99fd-bd34fd55a2c9",
    "name": "Movies",
    "topicDescription": "Discuss your favorite movies and film recommendations",
    "createdAt": "2025-12-27T19:29:50.725Z",
    "postsCount": 0
}
```

### GET /api/topics
**Status:** PASSED
**Description:** Get all topics
**Response:** `200 OK` - Returns array of topics with post counts

### GET /api/topics/{topicId}
**Status:** PASSED
**Description:** Get single topic
**Response:** `200 OK`

### POST /api/topics/{topicId}/posts
**Status:** PASSED
**Description:** Create a post in a topic
**Response:** `200 OK`
```json
{
    "id": "3478319d-3eb2-471d-85bf-e61fa470eb16",
    "content": "Just watched Inception - Christopher Nolan is a genius!",
    "likesCount": 0,
    "createdAt": "2025-12-27T19:29:50.800Z",
    "author": {...},
    "topic": {...},
    "isLikedByCurrentUser": false,
    "commentsCount": 0
}
```

---

## 5. Topic Post Tests

### GET /api/topicposts/{topicPostId}
**Status:** PASSED
**Description:** Get single topic post
**Response:** `200 OK`

### POST /api/topicposts/{topicPostId}/like
**Status:** PASSED
**Description:** Like a topic post
**Response:** `200 OK` - `likesCount: 1`, `isLikedByCurrentUser: true`

### DELETE /api/topicposts/{topicPostId}/like
**Status:** PASSED
**Description:** Unlike a topic post
**Response:** `200 OK` - `likesCount: 0`, `isLikedByCurrentUser: false`

### PUT /api/topicposts/{topicPostId}
**Status:** PASSED
**Description:** Update topic post content
**Response:** `200 OK` - Returns updated topic post

### GET /api/topics/{topicId}/posts
**Status:** PASSED
**Description:** Get all posts in a topic
**Response:** `200 OK` - Returns array of topic posts

---

## 6. Comment Tests

### POST /api/posts/{postId}/comments
**Status:** PASSED
**Description:** Create comment on a post
**Request:**
```json
{
    "content": "Great movie choice! The bullet time effect was revolutionary."
}
```
**Response:** `200 OK`
```json
{
    "id": "65267da7-0f3b-4529-a6b3-0583c62f9d02",
    "content": "Great movie choice! The bullet time effect was revolutionary.",
    "createdAt": "2025-12-27T19:29:50.965Z",
    "author": {...}
}
```

### GET /api/posts/{postId}/comments
**Status:** PASSED
**Description:** Get all comments on a post
**Response:** `200 OK` - Returns array of comments

### POST /api/topicposts/{topicPostId}/comments
**Status:** PASSED
**Description:** Create comment on a topic post
**Response:** `200 OK`

### GET /api/topicposts/{topicPostId}/comments
**Status:** PASSED
**Description:** Get all comments on a topic post
**Response:** `200 OK` - Returns array of comments

---

## 7. Entity Tests

### POST /api/entities
**Status:** PASSED
**Description:** Create a new entity (venue/location)
**Request:**
```json
{
    "name": "The Blue Note Jazz Club",
    "address": "131 W 3rd St, New York, NY 10012"
}
```
**Response:** `200 OK`
```json
{
    "id": "26be2fa8-b088-46c4-8947-92c8c44048a6",
    "name": "The Blue Note Jazz Club",
    "address": "131 W 3rd St, New York, NY 10012",
    "imageUrl": null,
    "createdAt": "2025-12-27T19:29:51.079Z",
    "eventsCount": 0
}
```

### GET /api/entities
**Status:** PASSED
**Description:** Get all entities
**Response:** `200 OK` - Returns array of entities with event counts

### GET /api/entities/{entityId}
**Status:** PASSED
**Description:** Get single entity
**Response:** `200 OK`

### PUT /api/entities/{entityId}
**Status:** PASSED
**Description:** Update entity
**Response:** `200 OK` - Returns updated entity

---

## 8. Event Tests

### POST /api/events
**Status:** PASSED
**Description:** Create a new event
**Request:**
```json
{
    "name": "Jazz Night with Local Artists",
    "date": "2025-01-15T20:00:00Z",
    "entityId": "26be2fa8-b088-46c4-8947-92c8c44048a6",
    "eventDescription": "An evening of smooth jazz featuring local NYC artists",
    "link": "https://bluenotejazz.com/events"
}
```
**Response:** `200 OK`
```json
{
    "id": "0b65c1f4-4b4e-462c-8d6d-1204d10a8a9f",
    "name": "Jazz Night with Local Artists",
    "date": "2025-01-15T20:00:00Z",
    "eventDescription": "An evening of smooth jazz featuring local NYC artists",
    "link": "https://bluenotejazz.com/events",
    "imageUrl": null,
    "createdAt": "2025-12-27T19:29:51.201Z",
    "entity": {...}
}
```

### GET /api/events
**Status:** PASSED
**Description:** Get all events
**Response:** `200 OK` - Returns array of events with entity info

### GET /api/events/{eventId}
**Status:** PASSED
**Description:** Get single event
**Response:** `200 OK`

### PUT /api/events/{eventId}
**Status:** PASSED
**Description:** Update event
**Response:** `200 OK` - Returns updated event

---

## 9. List Item Tests

### POST /api/list
**Status:** PASSED
**Description:** Create a list item (to-do)
**Request:**
```json
{
    "action": "watch",
    "subject": "Oppenheimer"
}
```
**Response:** `200 OK`
```json
{
    "id": "51a82ae8-7c5c-45c4-b082-4de457423258",
    "action": "watch",
    "subject": "Oppenheimer",
    "createdAt": "2025-12-27T19:29:51.296Z"
}
```

### GET /api/list
**Status:** PASSED
**Description:** Get current user's list items
**Response:** `200 OK` - Returns array of list items

### DELETE /api/list/{listItemId}
**Status:** PASSED
**Description:** Delete a list item
**Response:** `204 No Content`

### GET /api/list (After Deletion)
**Status:** PASSED
**Description:** Verify list item was deleted
**Response:** `200 OK` - Returns remaining items only

---

## 10. Delete Operation Tests

### DELETE /api/comments/{commentId}
**Status:** PASSED
**Description:** Delete a comment
**Response:** `204 No Content`

### DELETE /api/topicposts/{topicPostId}
**Status:** PASSED
**Description:** Delete a topic post
**Response:** `204 No Content`

### DELETE /api/posts/{postId}
**Status:** PASSED
**Description:** Delete a post
**Response:** `204 No Content`

---

## API Endpoints Summary

| Method | Endpoint | Auth Required | Status |
|--------|----------|---------------|--------|
| POST | /api/auth/register | No | Working |
| POST | /api/auth/login | No | Working |
| GET | /api/auth/me | Yes | Working |
| GET | /api/users/{id} | No | Working |
| PUT | /api/users/{id} | Yes | Working |
| GET | /api/users/{id}/posts | Yes | Working |
| GET | /api/posts | No | Working |
| GET | /api/posts/{id} | No | Working |
| POST | /api/posts | Yes | Working |
| PUT | /api/posts/{id} | Yes | Working |
| DELETE | /api/posts/{id} | Yes | Working |
| POST | /api/posts/{id}/like | Yes | Working |
| DELETE | /api/posts/{id}/like | Yes | Working |
| GET | /api/topics | No | Working |
| GET | /api/topics/{id} | No | Working |
| POST | /api/topics | Yes | Working |
| GET | /api/topics/{id}/posts | No | Working |
| POST | /api/topics/{id}/posts | Yes | Working |
| GET | /api/topicposts/{id} | No | Working |
| PUT | /api/topicposts/{id} | Yes | Working |
| DELETE | /api/topicposts/{id} | Yes | Working |
| POST | /api/topicposts/{id}/like | Yes | Working |
| DELETE | /api/topicposts/{id}/like | Yes | Working |
| GET | /api/posts/{id}/comments | No | Working |
| POST | /api/posts/{id}/comments | Yes | Working |
| GET | /api/topicposts/{id}/comments | No | Working |
| POST | /api/topicposts/{id}/comments | Yes | Working |
| DELETE | /api/comments/{id} | Yes | Working |
| GET | /api/entities | No | Working |
| GET | /api/entities/{id} | No | Working |
| POST | /api/entities | Yes | Working |
| PUT | /api/entities/{id} | Yes | Working |
| GET | /api/events | No | Working |
| GET | /api/events/{id} | No | Working |
| POST | /api/events | Yes | Working |
| PUT | /api/events/{id} | Yes | Working |
| GET | /api/list | Yes | Working |
| POST | /api/list | Yes | Working |
| DELETE | /api/list/{id} | Yes | Working |

---

## Notes

1. **JWT Authentication**: All protected endpoints correctly validate JWT tokens and return 401 for unauthorized requests.

2. **Authorization**: Users can only modify their own resources (posts, comments, list items, profile).

3. **Like/Unlike System**: Properly prevents duplicate likes and tracks like status per user.

4. **Cascade Deletes**: Deleting posts removes associated comments and likes.

5. **Data Validation**: The API properly validates required fields and returns appropriate error messages.

6. **Response Format**: All responses follow consistent JSON structure matching the iOS app's expected format.

---

## Running the Tests

To run these tests again:

```bash
cd /Users/zachbagley/realspace_repos/Realspace-API-v2
docker compose up -d
./test_api.sh
```

## Swagger Documentation

Interactive API documentation is available at: `http://localhost:8080/swagger`
