#!/bin/bash

# API Testing Script for Realspace API v2
# This script tests all API endpoints

BASE_URL="http://localhost:8080/api"
TOKEN=""
USER_ID=""
POST_ID=""
TOPIC_ID=""
TOPIC_POST_ID=""
COMMENT_ID=""
ENTITY_ID=""
EVENT_ID=""
LIST_ITEM_ID=""

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

echo "=========================================="
echo "Realspace API v2 - Endpoint Testing"
echo "=========================================="
echo ""

# Helper function to make requests and show results
test_endpoint() {
    local method=$1
    local endpoint=$2
    local data=$3
    local auth=$4
    local description=$5

    echo -e "${YELLOW}Testing: ${description}${NC}"
    echo "  ${method} ${endpoint}"

    if [ -n "$auth" ] && [ -n "$TOKEN" ]; then
        if [ -n "$data" ]; then
            response=$(curl -s -w "\n%{http_code}" -X "$method" "${BASE_URL}${endpoint}" \
                -H "Content-Type: application/json" \
                -H "Authorization: Bearer ${TOKEN}" \
                -d "$data")
        else
            response=$(curl -s -w "\n%{http_code}" -X "$method" "${BASE_URL}${endpoint}" \
                -H "Content-Type: application/json" \
                -H "Authorization: Bearer ${TOKEN}")
        fi
    else
        if [ -n "$data" ]; then
            response=$(curl -s -w "\n%{http_code}" -X "$method" "${BASE_URL}${endpoint}" \
                -H "Content-Type: application/json" \
                -d "$data")
        else
            response=$(curl -s -w "\n%{http_code}" -X "$method" "${BASE_URL}${endpoint}" \
                -H "Content-Type: application/json")
        fi
    fi

    http_code=$(echo "$response" | tail -n1)
    body=$(echo "$response" | sed '$d')

    if [[ "$http_code" =~ ^2 ]]; then
        echo -e "  ${GREEN}Status: ${http_code} OK${NC}"
    else
        echo -e "  ${RED}Status: ${http_code} FAILED${NC}"
    fi
    echo "  Response: $(echo "$body" | head -c 500)"
    echo ""

    # Return the body for parsing
    echo "$body"
}

echo "=========================================="
echo "1. AUTHENTICATION TESTS"
echo "=========================================="
echo ""

# Test Register
echo "--- Register New User ---"
register_response=$(curl -s -X POST "${BASE_URL}/auth/register" \
    -H "Content-Type: application/json" \
    -d '{
        "username": "testuser",
        "displayName": "Test User",
        "email": "test@example.com",
        "password": "password123",
        "bio": "This is a test user bio"
    }')
echo "POST /api/auth/register"
echo "Response: $register_response"
TOKEN=$(echo "$register_response" | grep -o '"token":"[^"]*"' | cut -d'"' -f4)
USER_ID=$(echo "$register_response" | grep -o '"id":"[^"]*"' | head -1 | cut -d'"' -f4)
echo "Token extracted: ${TOKEN:0:50}..."
echo "User ID: $USER_ID"
echo ""

# Test Register duplicate
echo "--- Register Duplicate User (should fail) ---"
dup_response=$(curl -s -X POST "${BASE_URL}/auth/register" \
    -H "Content-Type: application/json" \
    -d '{
        "username": "testuser",
        "displayName": "Test User 2",
        "email": "test2@example.com",
        "password": "password123"
    }')
echo "POST /api/auth/register (duplicate username)"
echo "Response: $dup_response"
echo ""

# Test Login
echo "--- Login ---"
login_response=$(curl -s -X POST "${BASE_URL}/auth/login" \
    -H "Content-Type: application/json" \
    -d '{
        "email": "test@example.com",
        "password": "password123"
    }')
echo "POST /api/auth/login"
echo "Response: $login_response"
echo ""

# Test Login with wrong password
echo "--- Login with Wrong Password (should fail) ---"
wrong_login=$(curl -s -X POST "${BASE_URL}/auth/login" \
    -H "Content-Type: application/json" \
    -d '{
        "email": "test@example.com",
        "password": "wrongpassword"
    }')
echo "POST /api/auth/login (wrong password)"
echo "Response: $wrong_login"
echo ""

# Test Get Current User
echo "--- Get Current User (authenticated) ---"
me_response=$(curl -s -X GET "${BASE_URL}/auth/me" \
    -H "Authorization: Bearer ${TOKEN}")
echo "GET /api/auth/me"
echo "Response: $me_response"
echo ""

# Test Get Current User without auth
echo "--- Get Current User (unauthenticated - should fail) ---"
me_unauth=$(curl -s -w "\nHTTP_CODE:%{http_code}" -X GET "${BASE_URL}/auth/me")
echo "GET /api/auth/me (no auth)"
echo "Response: $me_unauth"
echo ""

echo "=========================================="
echo "2. USER TESTS"
echo "=========================================="
echo ""

# Get User Profile
echo "--- Get User Profile ---"
user_response=$(curl -s -X GET "${BASE_URL}/users/${USER_ID}")
echo "GET /api/users/${USER_ID}"
echo "Response: $user_response"
echo ""

# Update User Profile
echo "--- Update User Profile ---"
update_user=$(curl -s -X PUT "${BASE_URL}/users/${USER_ID}" \
    -H "Content-Type: application/json" \
    -H "Authorization: Bearer ${TOKEN}" \
    -d '{
        "displayName": "Updated Test User",
        "bio": "Updated bio"
    }')
echo "PUT /api/users/${USER_ID}"
echo "Response: $update_user"
echo ""

echo "=========================================="
echo "3. POST TESTS"
echo "=========================================="
echo ""

# Create Post
echo "--- Create Post ---"
post_response=$(curl -s -X POST "${BASE_URL}/posts" \
    -H "Content-Type: application/json" \
    -H "Authorization: Bearer ${TOKEN}" \
    -d '{
        "action": "watched",
        "subject": "The Matrix",
        "content": "An amazing sci-fi movie about reality and choice"
    }')
echo "POST /api/posts"
echo "Response: $post_response"
POST_ID=$(echo "$post_response" | grep -o '"id":"[^"]*"' | head -1 | cut -d'"' -f4)
echo "Post ID: $POST_ID"
echo ""

# Get All Posts
echo "--- Get All Posts ---"
posts=$(curl -s -X GET "${BASE_URL}/posts")
echo "GET /api/posts"
echo "Response: $posts"
echo ""

# Get Single Post
echo "--- Get Single Post ---"
single_post=$(curl -s -X GET "${BASE_URL}/posts/${POST_ID}")
echo "GET /api/posts/${POST_ID}"
echo "Response: $single_post"
echo ""

# Like Post
echo "--- Like Post ---"
like_response=$(curl -s -X POST "${BASE_URL}/posts/${POST_ID}/like" \
    -H "Authorization: Bearer ${TOKEN}")
echo "POST /api/posts/${POST_ID}/like"
echo "Response: $like_response"
echo ""

# Like Post Again (should fail)
echo "--- Like Post Again (should fail) ---"
like_again=$(curl -s -X POST "${BASE_URL}/posts/${POST_ID}/like" \
    -H "Authorization: Bearer ${TOKEN}")
echo "POST /api/posts/${POST_ID}/like (duplicate)"
echo "Response: $like_again"
echo ""

# Unlike Post
echo "--- Unlike Post ---"
unlike_response=$(curl -s -X DELETE "${BASE_URL}/posts/${POST_ID}/like" \
    -H "Authorization: Bearer ${TOKEN}")
echo "DELETE /api/posts/${POST_ID}/like"
echo "Response: $unlike_response"
echo ""

# Update Post
echo "--- Update Post ---"
update_post=$(curl -s -X PUT "${BASE_URL}/posts/${POST_ID}" \
    -H "Content-Type: application/json" \
    -H "Authorization: Bearer ${TOKEN}" \
    -d '{
        "content": "Updated content - still an amazing movie!"
    }')
echo "PUT /api/posts/${POST_ID}"
echo "Response: $update_post"
echo ""

# Get User Posts
echo "--- Get User Posts ---"
user_posts=$(curl -s -X GET "${BASE_URL}/users/${USER_ID}/posts" \
    -H "Authorization: Bearer ${TOKEN}")
echo "GET /api/users/${USER_ID}/posts"
echo "Response: $user_posts"
echo ""

echo "=========================================="
echo "4. TOPIC TESTS"
echo "=========================================="
echo ""

# Create Topic
echo "--- Create Topic ---"
topic_response=$(curl -s -X POST "${BASE_URL}/topics" \
    -H "Content-Type: application/json" \
    -H "Authorization: Bearer ${TOKEN}" \
    -d '{
        "name": "Movies",
        "topicDescription": "Discuss your favorite movies and film recommendations"
    }')
echo "POST /api/topics"
echo "Response: $topic_response"
TOPIC_ID=$(echo "$topic_response" | grep -o '"id":"[^"]*"' | head -1 | cut -d'"' -f4)
echo "Topic ID: $TOPIC_ID"
echo ""

# Get All Topics
echo "--- Get All Topics ---"
topics=$(curl -s -X GET "${BASE_URL}/topics")
echo "GET /api/topics"
echo "Response: $topics"
echo ""

# Get Single Topic
echo "--- Get Single Topic ---"
single_topic=$(curl -s -X GET "${BASE_URL}/topics/${TOPIC_ID}")
echo "GET /api/topics/${TOPIC_ID}"
echo "Response: $single_topic"
echo ""

# Create Topic Post
echo "--- Create Topic Post ---"
topic_post_response=$(curl -s -X POST "${BASE_URL}/topics/${TOPIC_ID}/posts" \
    -H "Content-Type: application/json" \
    -H "Authorization: Bearer ${TOKEN}" \
    -d '{
        "content": "Just watched Inception - Christopher Nolan is a genius!"
    }')
echo "POST /api/topics/${TOPIC_ID}/posts"
echo "Response: $topic_post_response"
TOPIC_POST_ID=$(echo "$topic_post_response" | grep -o '"id":"[^"]*"' | head -1 | cut -d'"' -f4)
echo "Topic Post ID: $TOPIC_POST_ID"
echo ""

# Get Topic Posts
echo "--- Get Topic Posts ---"
topic_posts=$(curl -s -X GET "${BASE_URL}/topics/${TOPIC_ID}/posts")
echo "GET /api/topics/${TOPIC_ID}/posts"
echo "Response: $topic_posts"
echo ""

echo "=========================================="
echo "5. TOPIC POST TESTS"
echo "=========================================="
echo ""

# Get Single Topic Post
echo "--- Get Single Topic Post ---"
single_tp=$(curl -s -X GET "${BASE_URL}/topicposts/${TOPIC_POST_ID}")
echo "GET /api/topicposts/${TOPIC_POST_ID}"
echo "Response: $single_tp"
echo ""

# Like Topic Post
echo "--- Like Topic Post ---"
like_tp=$(curl -s -X POST "${BASE_URL}/topicposts/${TOPIC_POST_ID}/like" \
    -H "Authorization: Bearer ${TOKEN}")
echo "POST /api/topicposts/${TOPIC_POST_ID}/like"
echo "Response: $like_tp"
echo ""

# Unlike Topic Post
echo "--- Unlike Topic Post ---"
unlike_tp=$(curl -s -X DELETE "${BASE_URL}/topicposts/${TOPIC_POST_ID}/like" \
    -H "Authorization: Bearer ${TOKEN}")
echo "DELETE /api/topicposts/${TOPIC_POST_ID}/like"
echo "Response: $unlike_tp"
echo ""

# Update Topic Post
echo "--- Update Topic Post ---"
update_tp=$(curl -s -X PUT "${BASE_URL}/topicposts/${TOPIC_POST_ID}" \
    -H "Content-Type: application/json" \
    -H "Authorization: Bearer ${TOKEN}" \
    -d '{
        "content": "Updated: Inception is mind-bending! Highly recommend."
    }')
echo "PUT /api/topicposts/${TOPIC_POST_ID}"
echo "Response: $update_tp"
echo ""

echo "=========================================="
echo "6. COMMENT TESTS"
echo "=========================================="
echo ""

# Create Comment on Post
echo "--- Create Comment on Post ---"
comment_response=$(curl -s -X POST "${BASE_URL}/posts/${POST_ID}/comments" \
    -H "Content-Type: application/json" \
    -H "Authorization: Bearer ${TOKEN}" \
    -d '{
        "content": "Great movie choice! The bullet time effect was revolutionary."
    }')
echo "POST /api/posts/${POST_ID}/comments"
echo "Response: $comment_response"
COMMENT_ID=$(echo "$comment_response" | grep -o '"id":"[^"]*"' | head -1 | cut -d'"' -f4)
echo "Comment ID: $COMMENT_ID"
echo ""

# Get Post Comments
echo "--- Get Post Comments ---"
post_comments=$(curl -s -X GET "${BASE_URL}/posts/${POST_ID}/comments")
echo "GET /api/posts/${POST_ID}/comments"
echo "Response: $post_comments"
echo ""

# Create Comment on Topic Post
echo "--- Create Comment on Topic Post ---"
tp_comment=$(curl -s -X POST "${BASE_URL}/topicposts/${TOPIC_POST_ID}/comments" \
    -H "Content-Type: application/json" \
    -H "Authorization: Bearer ${TOKEN}" \
    -d '{
        "content": "Nolan is amazing! Have you seen Interstellar?"
    }')
echo "POST /api/topicposts/${TOPIC_POST_ID}/comments"
echo "Response: $tp_comment"
echo ""

# Get Topic Post Comments
echo "--- Get Topic Post Comments ---"
tp_comments=$(curl -s -X GET "${BASE_URL}/topicposts/${TOPIC_POST_ID}/comments")
echo "GET /api/topicposts/${TOPIC_POST_ID}/comments"
echo "Response: $tp_comments"
echo ""

echo "=========================================="
echo "7. ENTITY TESTS"
echo "=========================================="
echo ""

# Create Entity
echo "--- Create Entity ---"
entity_response=$(curl -s -X POST "${BASE_URL}/entities" \
    -H "Content-Type: application/json" \
    -H "Authorization: Bearer ${TOKEN}" \
    -d '{
        "name": "The Blue Note Jazz Club",
        "address": "131 W 3rd St, New York, NY 10012"
    }')
echo "POST /api/entities"
echo "Response: $entity_response"
ENTITY_ID=$(echo "$entity_response" | grep -o '"id":"[^"]*"' | head -1 | cut -d'"' -f4)
echo "Entity ID: $ENTITY_ID"
echo ""

# Get All Entities
echo "--- Get All Entities ---"
entities=$(curl -s -X GET "${BASE_URL}/entities")
echo "GET /api/entities"
echo "Response: $entities"
echo ""

# Get Single Entity
echo "--- Get Single Entity ---"
single_entity=$(curl -s -X GET "${BASE_URL}/entities/${ENTITY_ID}")
echo "GET /api/entities/${ENTITY_ID}"
echo "Response: $single_entity"
echo ""

# Update Entity
echo "--- Update Entity ---"
update_entity=$(curl -s -X PUT "${BASE_URL}/entities/${ENTITY_ID}" \
    -H "Content-Type: application/json" \
    -H "Authorization: Bearer ${TOKEN}" \
    -d '{
        "name": "Blue Note Jazz Club",
        "address": "131 W 3rd St, Greenwich Village, New York, NY 10012"
    }')
echo "PUT /api/entities/${ENTITY_ID}"
echo "Response: $update_entity"
echo ""

echo "=========================================="
echo "8. EVENT TESTS"
echo "=========================================="
echo ""

# Create Event
echo "--- Create Event ---"
event_response=$(curl -s -X POST "${BASE_URL}/events" \
    -H "Content-Type: application/json" \
    -H "Authorization: Bearer ${TOKEN}" \
    -d "{
        \"name\": \"Jazz Night with Local Artists\",
        \"date\": \"2025-01-15T20:00:00Z\",
        \"entityId\": \"${ENTITY_ID}\",
        \"eventDescription\": \"An evening of smooth jazz featuring local NYC artists\",
        \"link\": \"https://bluenotejazz.com/events\"
    }")
echo "POST /api/events"
echo "Response: $event_response"
EVENT_ID=$(echo "$event_response" | grep -o '"id":"[^"]*"' | head -1 | cut -d'"' -f4)
echo "Event ID: $EVENT_ID"
echo ""

# Get All Events
echo "--- Get All Events ---"
events=$(curl -s -X GET "${BASE_URL}/events")
echo "GET /api/events"
echo "Response: $events"
echo ""

# Get Single Event
echo "--- Get Single Event ---"
single_event=$(curl -s -X GET "${BASE_URL}/events/${EVENT_ID}")
echo "GET /api/events/${EVENT_ID}"
echo "Response: $single_event"
echo ""

# Update Event
echo "--- Update Event ---"
update_event=$(curl -s -X PUT "${BASE_URL}/events/${EVENT_ID}" \
    -H "Content-Type: application/json" \
    -H "Authorization: Bearer ${TOKEN}" \
    -d '{
        "name": "Jazz Night - SOLD OUT",
        "eventDescription": "SOLD OUT - An evening of smooth jazz featuring local NYC artists"
    }')
echo "PUT /api/events/${EVENT_ID}"
echo "Response: $update_event"
echo ""

echo "=========================================="
echo "9. LIST ITEM TESTS"
echo "=========================================="
echo ""

# Create List Item
echo "--- Create List Item ---"
list_response=$(curl -s -X POST "${BASE_URL}/list" \
    -H "Content-Type: application/json" \
    -H "Authorization: Bearer ${TOKEN}" \
    -d '{
        "action": "watch",
        "subject": "Oppenheimer"
    }')
echo "POST /api/list"
echo "Response: $list_response"
LIST_ITEM_ID=$(echo "$list_response" | grep -o '"id":"[^"]*"' | head -1 | cut -d'"' -f4)
echo "List Item ID: $LIST_ITEM_ID"
echo ""

# Create another List Item
echo "--- Create Another List Item ---"
list_response2=$(curl -s -X POST "${BASE_URL}/list" \
    -H "Content-Type: application/json" \
    -H "Authorization: Bearer ${TOKEN}" \
    -d '{
        "action": "read",
        "subject": "Dune by Frank Herbert"
    }')
echo "POST /api/list"
echo "Response: $list_response2"
echo ""

# Get List Items
echo "--- Get List Items ---"
list_items=$(curl -s -X GET "${BASE_URL}/list" \
    -H "Authorization: Bearer ${TOKEN}")
echo "GET /api/list"
echo "Response: $list_items"
echo ""

# Delete List Item
echo "--- Delete List Item ---"
delete_list=$(curl -s -w "\nHTTP_CODE:%{http_code}" -X DELETE "${BASE_URL}/list/${LIST_ITEM_ID}" \
    -H "Authorization: Bearer ${TOKEN}")
echo "DELETE /api/list/${LIST_ITEM_ID}"
echo "Response: $delete_list"
echo ""

# Verify deletion
echo "--- Verify List Items After Deletion ---"
list_after=$(curl -s -X GET "${BASE_URL}/list" \
    -H "Authorization: Bearer ${TOKEN}")
echo "GET /api/list"
echo "Response: $list_after"
echo ""

echo "=========================================="
echo "10. CLEANUP / DELETE TESTS"
echo "=========================================="
echo ""

# Delete Comment
echo "--- Delete Comment ---"
delete_comment=$(curl -s -w "\nHTTP_CODE:%{http_code}" -X DELETE "${BASE_URL}/comments/${COMMENT_ID}" \
    -H "Authorization: Bearer ${TOKEN}")
echo "DELETE /api/comments/${COMMENT_ID}"
echo "Response: $delete_comment"
echo ""

# Delete Topic Post
echo "--- Delete Topic Post ---"
delete_tp=$(curl -s -w "\nHTTP_CODE:%{http_code}" -X DELETE "${BASE_URL}/topicposts/${TOPIC_POST_ID}" \
    -H "Authorization: Bearer ${TOKEN}")
echo "DELETE /api/topicposts/${TOPIC_POST_ID}"
echo "Response: $delete_tp"
echo ""

# Delete Post
echo "--- Delete Post ---"
delete_post=$(curl -s -w "\nHTTP_CODE:%{http_code}" -X DELETE "${BASE_URL}/posts/${POST_ID}" \
    -H "Authorization: Bearer ${TOKEN}")
echo "DELETE /api/posts/${POST_ID}"
echo "Response: $delete_post"
echo ""

echo "=========================================="
echo "TESTING COMPLETE"
echo "=========================================="
