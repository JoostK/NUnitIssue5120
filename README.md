```shell
dotnet test
```

output:

```
Restore complete (0,4s)
  Issue5120 net10.0 succeeded (0,3s) → Issue5120/bin/Debug/net10.0/Issue5120.dll
NUnit Adapter 6.1.0.0: Test execution started
Running all tests in /Users/joost/Development/Github/nunit/Issue5120/Issue5120/bin/Debug/net10.0/Issue5120.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
Running PreservedExecutionContext
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /Users/joost/Development/Github/nunit/Issue5120/Issue5120
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/1.1 GET http://localhost/ - - -
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[0]
      Executing endpoint 'HTTP: GET /'
======[ Logged from request handler ]======
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[1]
      Executed endpoint 'HTTP: GET /'
info: Microsoft.AspNetCore.Hosting.Diagnostics[2]
      Request finished HTTP/1.1 GET http://localhost/ - 200 - - 13.4577ms

Running SuppressedExecutionContext
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /Users/joost/Development/Github/nunit/Issue5120/Issue5120
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/1.1 GET http://localhost/ - - -
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[0]
      Executing endpoint 'HTTP: GET /'
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[1]
      Executed endpoint 'HTTP: GET /'
info: Microsoft.AspNetCore.Hosting.Diagnostics[2]
      Request finished HTTP/1.1 GET http://localhost/ - 200 - - 1.3783ms

NUnit Adapter 6.1.0.0: Test execution complete
  Issue5120 test net10.0 succeeded (0,9s)

Test summary: total: 2, failed: 0, succeeded: 2, skipped: 0, duration: 0,9s
Build succeeded in 1,7s
```

The key difference is that `PreservedExecutionContext` has resulted in outputting
`======[ Logged from request handler ]======`, which has gone missing in `SuppressedExecutionContext`.
