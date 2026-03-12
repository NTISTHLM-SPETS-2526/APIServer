/*
REST
 C reate =  POST
 R ead   =  GET
 U pdate =  PUT
 D elete =  DELETE
*/

// TeknikPassion

var builder = WebApplication.CreateBuilder(args);
WebApplication app = builder.Build();

app.Urls.Add("http://*:5147");
app.Urls.Add("http://localhost:5147");

List<Teacher> teachers = [
  new() { Name = "Micke", Subject = "PRR", Salary = 51000},
  new() { Name = "Martin", Subject = "DIG", Salary = 50999},
  new() { Name = "Liv", Subject = "MAT", Salary = 51001},
];


app.MapGet("/", SayHello);
app.MapGet("/micke", GetMicke);
app.MapGet("/teacher/{n}", GetTeacher);
app.MapGet("/teacher/", ListTeachers);
app.MapPost("/teacher/", AddTeacher);



app.Run();

static string SayHello()
{
  return "Hello spetsen!";
}

void AddTeacher(Teacher t) => teachers.Add(t);
List<Teacher> ListTeachers() => teachers;

IResult GetTeacher(int n)
{
  if (n < 0 || n >= teachers.Count)
  {
    return Results.NotFound();
  }

  return Results.Ok(teachers[n]);
}

static Teacher GetMicke()
{
  Teacher t = new()
  {
    Name = "Micke",
    Subject = "PRR",
    Salary = 51000
  };

  return t;
}