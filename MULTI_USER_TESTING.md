# Multi-User Chat Testing Guide

## Problem Solved
Previously, when multiple users accessed the chat application simultaneously, their conversations were mixed together because all users were identified as "Anonymous User". This caused confusion and privacy issues.

## Solution Implemented
Each browser now gets a unique UUID that persists in localStorage. This UUID is used to create unique user identities on the backend, ensuring each browser session has its own separate chat history.

## How It Works

### Frontend Changes
1. **Browser UUID Generation**: Each browser generates a unique UUID v4 on first visit
2. **Persistent Storage**: UUID is stored in localStorage with key `therapist_chat_browser_uuid`
3. **User Identification**: Messages are sent with `userName: "Browser-{uuid}"` instead of "Anonymous User"
4. **Session Management**: "New Session" button allows generating a new UUID for testing

### Backend Changes
- No changes needed! The existing `CreateOrGetUserAsync` method already handles unique user names properly
- Each unique `userName` creates a separate user and chat history

## Testing Multi-User Scenarios

### Method 1: Multiple Browser Windows/Tabs
1. Open the application in multiple browser windows or tabs
2. Each will have a different UUID (check browser console for UUID logs)
3. Send messages from each window - they should be completely separate
4. Check the admin panel to see separate users and chats

### Method 2: Incognito/Private Browsing
1. Open the application in a regular browser window
2. Open the same application in an incognito/private window
3. Each will have different UUIDs and separate chat histories

### Method 3: Different Browsers
1. Open the application in Chrome
2. Open the same application in Firefox/Edge/Safari
3. Each browser will have its own UUID and chat history

### Method 4: Using "New Session" Button
1. Open the application
2. Send a few messages
3. Click "New Session" button (this generates a new UUID)
4. Send more messages - these will be in a separate chat session
5. The old chat history is preserved but not accessible from this session

## Debugging Features

### Console Logging
- Browser UUID is logged to console on page load
- Each message shows which user it's being sent as
- Look for logs like:
  ```
  🆔 Using existing browser UUID: 12345678-1234-4abc-9def-123456789abc
  📤 Sending message as user: Browser-12345678-1234-4abc-9def-123456789abc
  ```

### UI Features
- "New Session" button shows current Browser ID in tooltip
- Hover over the button to see the current UUID

## Verification Steps

1. **Check User Separation**: 
   - Open admin panel at `/admin`
   - Look at the user list - you should see multiple users with names like "Browser-{uuid}"
   - Each user should have their own chat history

2. **Check Chat Separation**:
   - In the admin panel, view different chats
   - Each chat should contain messages from only one browser session
   - No mixing of conversations between different browsers

3. **Check Persistence**:
   - Close and reopen the same browser
   - Chat history should be preserved
   - UUID should remain the same

## Technical Details

### UUID Format
- Standard UUID v4 format: `xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx`
- Generated using browser's Math.random() function
- Stored in localStorage for persistence across sessions

### User Naming Convention
- Frontend sends: `Browser-{uuid}`
- Backend creates users with this exact name
- Example: `Browser-12345678-1234-4abc-9def-123456789abc`

### Storage Key
- localStorage key: `therapist_chat_browser_uuid`
- Can be manually cleared for testing: `localStorage.removeItem('therapist_chat_browser_uuid')`

## Benefits

1. **Privacy**: Each browser session has completely separate chat history
2. **No User Registration**: No need for users to create accounts
3. **Persistent Identity**: Same browser maintains identity across sessions
4. **Easy Testing**: "New Session" button allows easy testing of multiple users
5. **Backward Compatible**: Existing functionality remains unchanged
