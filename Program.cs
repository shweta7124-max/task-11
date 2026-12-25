using CollectionsApp.Models;

Dictionary<int, Student> studentsById = new();

studentsById.Add(
    401,
    new Student(401, "Ana Lopez", 20, "Computer Science"));

studentsById.Add(
    402,
    new Student(402, "Luis Perez", 22, "Mathematics"));

Console.WriteLine($"Dictionary count: {studentsById.Count}");

bool wasAdded = studentsById.TryAdd(
    402,
    new Student(402, "Different Student", 22, "Mathematics"));

Console.WriteLine($"Added duplicate ID: {wasAdded}");

studentsById[403] = new Student(403, "Sara Kim", 21, "Physics");

Console.WriteLine($"Dictionary count: {studentsById.Count}");

Student student = studentsById[402];

Console.WriteLine($"Found student: {student}");

if (studentsById.TryGetValue(402, out Student? luis))
{
    Console.WriteLine($"Found: {luis}");
}
else
{
    Console.WriteLine("Student 402 was not found.");
}

Console.WriteLine(
    $"Contains student 401: {studentsById.ContainsKey(401)}");

Console.WriteLine(
    $"Contains Ana: {studentsById.ContainsValue(studentsById[401])}");

    Console.WriteLine("\nStudent IDs:");

foreach (int studentId in studentsById.Keys)
{
    Console.WriteLine($"Key: {studentId}");
}

Console.WriteLine("\nStudent values:");

foreach (Student studentValue in studentsById.Values)
{
    Console.WriteLine($"Value: {studentValue}");
}

Console.WriteLine("\nStudent dictionary entries:");

foreach (KeyValuePair<int, Student> entry in studentsById)
{
    Console.WriteLine($"{entry.Key}: {entry.Value}");
}

Console.WriteLine("\nUpdating Sara's information:");

studentsById[403] =
    new Student(403, "Sara Kim", 22, "Data Science");

Console.WriteLine(studentsById[403]);

Console.WriteLine("\nRemoving student 402:");

bool wasRemoved = studentsById.Remove(402);

Console.WriteLine($"Student removed: {wasRemoved}");
Console.WriteLine($"Dictionary count: {studentsById.Count}");

Console.WriteLine("\nClearing the dictionary:");

studentsById.Clear();

Console.WriteLine($"Dictionary count after clearing: {studentsById.Count}");

Console.WriteLine("\n--- Dictionary Exercises ---");

Dictionary<int, Student> exerciseStudents = new();

exerciseStudents.Add(
    501,
    new Student(501, "John", 20, "Computer Science"));

exerciseStudents.Add(
    502,
    new Student(502, "Mary", 21, "Mathematics"));

exerciseStudents.Add(
    503,
    new Student(503, "David", 22, "Physics"));

Console.WriteLine($"Student count: {exerciseStudents.Count}");

bool added = exerciseStudents.TryAdd(
    502,
    new Student(502, "Different Student", 23, "Engineering"));

Console.WriteLine($"Duplicate student added: {added}");
Console.WriteLine($"Student count: {exerciseStudents.Count}");

if (exerciseStudents.TryGetValue(502, out Student? foundStudent))
{
    Console.WriteLine($"Found student: {foundStudent}");
}
else
{
    Console.WriteLine("Student not found.");
}

Console.WriteLine("\nAll students:");

foreach (KeyValuePair<int, Student> entry in exerciseStudents)
{
    Console.WriteLine($"{entry.Key}: {entry.Value}");
}

Console.WriteLine("\nRemoving student 501:");

bool removed = exerciseStudents.Remove(501);

Console.WriteLine($"Student removed: {removed}");
Console.WriteLine($"Remaining students: {exerciseStudents.Count}");