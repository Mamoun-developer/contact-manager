# ContactManager API Reference (Angular Frontend Guide)

**Base URL** (check `ContactManager.Api/Properties/launchSettings.json` for your active profile):
- HTTPS: `https://localhost:7xxx` (or `http://localhost:5xxx` for HTTP)
- Swagger UI (Development): `https://localhost:7xxx/swagger`
- CORS enabled for: `http://localhost:4200`

> **Note on Enums:** All enums are serialized/deserialized as **strings** (`JsonStringEnumConverter`):
> - `PhoneType`: `"Mobile"` | `"Home"` | `"Work"` | `"Fax"`
> - `AddressType`: `"Home"` | `"Work"` | `"Other"`
> - `SocialPlatform`: `"LinkedIn"` | `"GitHub"` | `"Twitter"` | `"Website"` | `"Instagram"`

---

## 1. Contacts (`/api/contacts`)

### 1.1 Get Paged Contacts
- **URL:** `GET /api/contacts`
- **Query Parameters (all optional):**
  - `pageNumber` (int, default: `1`)
  - `pageSize` (int, default: `10`, max: `100`)
  - `searchTerm` (string — searches `FirstName`, `LastName`, `Company`, `PhoneNumber`)
  - `groupId` (int)
  - `isFavorite` (bool)
  - `sortBy` (string — `"LastName"` (default), `"FirstName"`, `"Company"`, `"CreatedAt"`)
  - `sortDescending` (bool, default: `false`)
- **Example:** `GET /api/contacts?pageNumber=1&pageSize=10&searchTerm=alice&isFavorite=true`
- **Response (`200 OK`):** `PagedResult<ContactSummaryDto>`
```json
{
  "items": [
    {
      "id": 1,
      "firstName": "Alice",
      "lastName": "Johnson",
      "jobTitle": "Engineering Manager",
      "company": "Acme Corp",
      "isFavorite": true,
      "primaryPhone": "+1-555-0101",
      "groups": [
        { "id": 2, "name": "Work", "colorHex": "#3B82F6" }
      ],
      "createdAtUtc": "2026-12-20T14:00:00Z",
      "updatedAtUtc": "2026-12-20T14:00:00Z"
    }
  ],
  "totalCount": 1,
  "pageNumber": 1,
  "pageSize": 10,
  "totalPages": 1,
  "hasPreviousPage": false,
  "hasNextPage": false
}
```

---

### 1.2 Get Contact By ID
- **URL:** `GET /api/contacts/{id}`
- **Response (`200 OK`):** `ContactDetailDto`
```json
{
  "id": 1,
  "firstName": "Alice",
  "lastName": "Johnson",
  "jobTitle": "Engineering Manager",
  "company": "Acme Corp",
  "notes": "Met at annual tech summit.",
  "isFavorite": true,
  "createdAtUtc": "2026-12-20T14:00:00Z",
  "updatedAtUtc": "2026-12-20T14:00:00Z",
  "phones": [
    { "id": 1, "phoneNumber": "+1-555-0101", "phoneType": "Work", "isPrimary": true }
  ],
  "addresses": [
    { "id": 1, "street": "100 Main St", "city": "Seattle", "state": "WA", "postalCode": "98101", "country": "USA", "addressType": "Work" }
  ],
  "socialProfiles": [
    { "id": 1, "platform": "LinkedIn", "profileUrl": "https://linkedin.com/in/alicejohnson" }
  ],
  "groups": [
    { "id": 2, "name": "Work", "colorHex": "#3B82F6" }
  ]
}
```

---

### 1.3 Create Contact
- **URL:** `POST /api/contacts`
- **Request Body (`CreateContactDto`):**
```json
{
  "firstName": "Sara",
  "lastName": "Connor",
  "jobTitle": "Product Manager",
  "company": "TechCo",
  "notes": "Optional notes",
  "isFavorite": false,
  "phones": [
    {
      "phoneNumber": "+1-555-0199",
      "phoneType": "Mobile",
      "isPrimary": true
    }
  ],
  "addresses": [
    {
      "street": "123 Innovation Way",
      "city": "Austin",
      "state": "TX",
      "postalCode": "78701",
      "country": "USA",
      "addressType": "Work"
    }
  ],
  "socialProfiles": [
    {
      "platform": "LinkedIn",
      "profileUrl": "https://linkedin.com/in/saraconnor"
    }
  ],
  "groupIds": [2, 4]
}
```
- **Response (`201 Created`):** `ContactDetailDto`

---

### 1.4 Update Contact
- **URL:** `PUT /api/contacts/{id}`
- **Request Body (`UpdateContactDto`):** Same shape as `CreateContactDto` (replaces/syncs `phones`, `addresses`, `socialProfiles`, and `groupIds`).
- **Response (`200 OK`):** `ContactDetailDto`

---

### 1.5 Toggle Favorite
- **URL:** `PATCH /api/contacts/{id}/favorite`
- **Request Body:** None
- **Response (`200 OK`):**
```json
{
  "id": 1,
  "isFavorite": true
}
```

---

### 1.6 Delete Contact
- **URL:** `DELETE /api/contacts/{id}`
- **Response (`204 No Content`)**

---

## 2. Groups (`/api/groups`)

### 2.1 Get All Groups
- **URL:** `GET /api/groups`
- **Response (`200 OK`):** `GroupDto[]`
```json
[
  {
    "id": 1,
    "name": "Family",
    "description": "Family members and relatives",
    "colorHex": "#10B981",
    "contactCount": 2
  }
]
```

### 2.2 Get Group By ID
- **URL:** `GET /api/groups/{id}`
- **Response (`200 OK`):** `GroupDto`

### 2.3 Create Group
- **URL:** `POST /api/groups`
- **Request Body (`CreateGroupDto`):**
```json
{
  "name": "Clients",
  "description": "External business clients",
  "colorHex": "#EF4444"
}
```
- **Response (`201 Created`):** `GroupDto`

### 2.4 Update Group
- **URL:** `PUT /api/groups/{id}`
- **Request Body (`UpdateGroupDto`):**
```json
{
  "name": "VIP Clients",
  "description": "Priority business clients",
  "colorHex": "#8B5CF6"
}
```
- **Response (`200 OK`):** `GroupDto`

### 2.5 Delete Group
- **URL:** `DELETE /api/groups/{id}`
- **Response (`204 No Content`)**

---

## 3. Error Responses (`ProblemDetails`)
All `400 Bad Request`, `404 Not Found`, and `500 Internal Server Error` responses return `application/problem+json`:
```json
{
  "status": 400,
  "title": "Validation Error",
  "detail": "First name is required.",
  "instance": "/api/contacts"
}
```
