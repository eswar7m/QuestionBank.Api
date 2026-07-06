# ASP.NET Core Web API Coding Challenge

## Overview

Implement a simple in-memory Question Management API using **ASP.NET Core Web API**.

The project contains the following classes:

* `QuestionRequest` (DTO)
* `Question` (Model)
* `QuestionController`

The `QuestionRequest` class already implements `IValidatableObject`, but its `Validate()` method is empty. Your task is to complete the validation logic and implement the QuestionController APIs.

**note**: This challenge was given as part of an Assessment (Hackerrank)

## Requirements

### 1. Complete `QuestionRequest` Validation

The `QuestionRequest` model contains the following properties:

```csharp
public class QuestionRequest : IValidatableObject
{
    public string Title { get; set; }

    public List<string> Options { get; set; }

    public string CorrectAnswer { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // TODO
    }
}
```

Implement the following validations.

&rarr; Required Field Validation

All fields are mandatory.

* `Title`
* `Options`
* `CorrectAnswer`

Use custom validation messages instead of the default messages.

Example messages:

* `Title is required.`
* `Options are required.`
* `CorrectAnswer is required.`

&rarr; Options Validation

The `Options` collection must contain **at least two values**.

If validation fails, return:

`At least 2 options are required.`

&rarr; Correct Answer Validation

The value of `CorrectAnswer` must exactly match one of the values present in `Options`.

If validation fails, return:

`CorrectAnswer must exist in Options.`

## 2. Complete the QuestionController

Implement the controller using an in-memory data store.

The controller should maintain:

* `ConcurrentDictionary<int, Question>`
* static `_nextId`

The `Question` model is:

```csharp
public class Question
{
    public int Id { get; set; }

    public string Title { get; set; }

    public List<string> Options { get; set; }

    public string CorrectAnswer { get; set; }
}
```

## Implement the following APIs

### 1. Create Question

```
POST /api/question
```

Request Body : `QuestionRequest`

Behavior

* Validate the request.
* Generate a unique Id.
* Store the question in the dictionary.
* Return the created object.

### 2. Get all Questions

```
GET /api/question/
```

Behavior

* Return all the questions.

### 3. Get Question by Id

```
GET /api/question/{id}
```

Behavior

* Return the matching question.
* Return **404 Not Found** if the Id does not exist.

### 4. Delete Question

```
DELETE /api/question/{id}
```

Behavior

* Remove the question from the dictionary.
* Return **204 No Content** on successful deletion.
* Return **404 Not Found** if the Id does not exist.

## Expected API Behavior

### Example 1 - Successful Create

&rarr; Request
```json
{
    "title": "Capital of India",
    "options": [
        "Delhi",
        "Mumbai",
        "Chennai"
    ],
    "correctAnswer": "Delhi"
}
```

&rarr; Response (201 Created)
```json
{
    "id": 1,
    "title": "Capital of India",
    "options": [
        "Delhi",
        "Mumbai",
        "Chennai"
    ],
    "correctAnswer": "Delhi"
}
```

### Example 2 - Missing Required Fields

&rarr; Request
```json
{
    "title": "",
    "options": null,
    "correctAnswer": ""
}
```

&rarr; Expected Response (400 Bad Request)
```json
{
    "errors": {
        "Title": [
            "Title is required."
        ],
        "Options": [
            "Options are required."
        ],
        "CorrectAnswer": [
            "CorrectAnswer is required."
        ]
    }
}
```

### Example 3 - Less Than Two Options

&rarr; Request
```json
{
    "title": "Sample Question",
    "options": [
        "A"
    ],
    "correctAnswer": "A"
}
```

&rarr; Expected Response (400 Bad Request)
```json
{
    "errors": {
        "Options": [
            "At least 2 options are required."
        ]
    }
}
```

### Example 4 - Correct Answer Not Present in Options

&rarr; Request
```json
{
    "title": "Capital of India",
    "options": [
        "Delhi",
        "Mumbai"
    ],
    "correctAnswer": "Chennai"
}
```

&rarr; Expected Response (400 Bad Request)
```json
{
    "errors": {
        "CorrectAnswer": [
            "CorrectAnswer must exist in Options."
        ]
    }
}
```

### Example 5 - Get Question

&rarr; Request
```
GET /api/question/1
```

&rarr; Response (200 OK)
```json
{
    "id": 1,
    "title": "Capital of India",
    "options": [
        "Delhi",
        "Mumbai",
        "Chennai"
    ],
    "correctAnswer": "Delhi"
}
```

### Example 6 - Get Non-Existing Question

&rarr; Request
```
GET /api/question/100
```

&rarr; Response
```
404 Not Found
```

### Example 7 - Delete Question

&rarr; Request
```
DELETE /api/question/1
```

&rarr; Response
```
204 No Content
```

### Example 8 - Delete Non-Existing Question

&rarr; Request
```
DELETE /api/question/100
```

&rarr; Response
```
404 Not Found
```