Several Notes
.NET
	- Difference between AddSingleton, AddScope & AddTransient
		Singleton -> Only one instance of the service is created.(Startup, Program)
		Scope -> Once per HTTP Request,  Shared within the scope of an HTTP request, services that need to maintain state within the context
		Transient -> A new instance is created every time it is requested, no sharing between different parts of the application
	
	- Explain lock
		Ensure that only one thread executes a portion of code, preventing race conditions when accesing shared resources.

	- Async and Await
		'async' marks a method as asynchronous and enables the use of 'await', which pauses execution without blocking the thread until Task or Task<T> completes, returning control to the caller without blocking the thread.
		NON blocking I/O -> HTTP Calls, database queries, file operations
		- Await for synchronous
			Cannot directly 'await' synchronous method; instead wrap the method in an asynchronous task. 
	- Asynchronous vs Thread
		Threading -> Creates dedicated OS threads
			Heavy CPU tasks
			Manual synchronization
			Expensive in memory and context switching
		Async/Await
			Tasks and continuations
			Does not create threads. It frees current thread while waiting for I/O
			Ideal for web requests, file I/O, database calls

	- What's the purpose of the finally block in a try-catch?
		It is a section of code that always run after try / catch, regardless and error or return statement. Clean up tasks.
	
	- Explain garbage collector, how to make sure objects are disposed (memory stream, event handlers)
		Part of the CLR, automatically manages memory for applications. Periodically identifies object that are no longer in use and reclaims their memory.
		Calling the using method.
		IDisposable
		Dispose in try/catch if using is not allowed.

  	- How does the "using" work? (for streams)
		Automatically disposes the resources whithin the block.
		Ensure disposal of IDisposable objects.

	- What kind of authentication have you used? 
		*JWT ->
			JSON Web Token
				Flow
				Client sends credentials (username, password)
				Server validates credentials and generates a JWT  
				Client Includes the JWT in the Authorization header of subsequent requests
				Server validates the JWT on every request
			header.payload.signature -> Algorithm, Claims(sub, email, roles, exp, iat), proof it wasn't tampered with
			Server never stores the token - it validates the signature on every request. Stateless by design
		*Basic Auth -> username/password in request
		API Key Authentication -> API Key in header, query string
		*OAuth 2.0 -> Token for identity verification
		Windows Authentication -> Windows logon crendetials

	- Have you used microsoft entra authentication?
		No. But....
		Use microsoft identity platform

  	- Difference between IQueryable y IEnumerable
		IQueryable -> Operates on remote data sources, filters are applied in the database, reduces network load.
		IEnumerable -> Operates in memory, fetches all records, then applies filter locally, less efficient for large datasets.

  	- How the inheritance in classes works?
		allows a derived (child) class to aquire fields, properties and methods from a base (parent). Code Reuse, extension, polymorphism
		- Polymorphism, allows objects of different classes to be treated as objects of a common base class. Same mathod name, different implementation.
		Base -> Animal, method->Eat
		Dog:Animal, Eat => Meat (validations)
		Parrot:Animal, Eat => Parrot, Vegetables (validations) 
	
  	- Multiple inheritance
		It is NOT supported. Instead, multiple interfaces

  	- Filters with linq?
		Typically with WHERE, select elements from a collection.
		Result set to contain only those elements that satisfy the condition.

	- Difference between Encapsulation and Abstraction?
		Abstraction -> Hide implementation, expose only what's needed. What you see and use?
		Encapsulataion -> Bundling data (fields) and methods that operate on that data into a single unit. How you keep it safe and controlled?
	
	How to implement CQRS?
		Common query responsability segregation. 
	
	Tasks vs Threads
		=> Task is for asynchronous operations (it's higher level)
		=> Thread is a basic unit of the operating system (it's a lower level, it takes resources like memory and CPU)
		=> Threads are for background process or to handle priority on the OS
		=> Threads are for long execution time
	
	Early binding vs Late binding
		=> early means that the object is asigned to a declared with a specific type
		=> late binding by contrast is when an object is asigned to a variable of type object or
 
	
	func => delegates, ref, out, in keywords
		=> Function, Action, Arrow function
		=> delegate is a reference to a method
		=> Ref is a reference to a variable
		=> Out is a reference to an object initialized inside of the funcion
		=> In is a reference to an object and specify that it could not be modified inside of the function
	
	How to return multiple values from a function
		=> That's possible using the keywords: Ref, Out
		=> Arrays
		=> Structures
		=> Tuples
	
	Generics
		=> Offer the option to design classes and methods that defer the specification of type
		=> GenericLists, OperationResult
 
	Middlewares
		=> Are for inject logic to the .Net Request Pipeline
		=> Logging, Validation
	
	Kubernetes
		=> Deployment: is the manifiest of the application used to create pods
		=> POD: is a set of containers. The normal way is to run a single container within a pod. It will be detroyed by any new deployment. So, do not call it by his IP
		=> Services: it's used to stabished the communication to the pods
			Cluster IP
			Load Balancer
			Ingress
			Node Port
		=> Ingress	
	
	OAuth => flujos
		=> Authorization Code Flow to authenticated applications on server side
		=> Authorization Code Flow with PKCE stand for Proof Key for Code Exchange
		=> Implicit flow
		=> Client Credentials Flow
	ACID
		A -> Atomicity - either all operations succeed or none do
		C -> Consistency - DB moves to one valid state to another valid state
		I -> Isolation - Concurrent transactions must not interfere with each other
		D -> Durabiity - Once a transaction is committed, its changes are permanently saved

	SOLID
		S -> Single Responsability, only one reason to change
		O -> Open/Closed, open for extension - closed for modification
		L -> Liskov Substitution, Subclasses should be replaceable for their base classes
		I -> Interface Segregation, Should not be forced to depend on interfaces they do not use
		D -> Depend on abstractions, not concrete implementations 
	
	RestFul 
		Systems or APIs that follow the REST architectural style. 
		Uses stateless
		Resource based communication over HTTP
		GET
		POST
		PUT
		DELETE
	

AZURE Service bus 
	how to make sure We process a message, if for some reason the subscriber failed, or network failed.
 
	have you used databricks?
		No
	have you used Kafka?
		Yes, Events architecture, consume/produce, commit/AutoCommit messages, create topics
	have you used ACP products?
		No
	have you used power apps (for reports)?
		No
	what do you check in a PR review?
		If I have any AI tool, Cursor, Claude, GH Copilot I use prompting to review the pull request. otherwise I check it manually, validating that all standards are met. Clean Code, tests are running, acceptance criteria of the bug or user story (rqx), solution must build, unit tests must run sucessfully.
	have you used AI? how do you use it?
		Yes, along with Spec Driven development, create designs and diagrams, implement changes, review pull request, Configure MCP to connect with other tools like Jira, ADO, database, docker, AWS

SQL
	HAVING -> filters grouped results after a GROUP BY.
		select Name, COUNT(Id)
		FROM table
		GROUP BY Name
		HAVING COUNT(Id) > 5;

	GROUP_BY -> groups rows with the same values. 
		Aggregate functions like COUNT, SUM, AVG, MAX, MIN
		SELECT Country, COUNT(CustomerID) AS NumberOfCustomers
		FROM Customers
		GROUP BY Country;

	JOIN -> combines rows from two or more tables
		INNER -> Returns rows with matching in both tables
		LEFT -> Returns all rows from the left table and matching rows from the right; unmatched right become NULL
		RIGHT -> Returns all rows from the right table and matching rows from the left.
		FULL OUTER -> Returns all rows. Matching where possible and filling NULL where not.

	COUNT without GROUP BY
	returns a single aggregate value for the entire result

	COUNT with GROUP BY
	returns one count per group

	DELETE vs TRUNCATE
		DELETE -> removes specific rows or all rows optionally with WHERE
		TRUNCATE -> Removes all rows.

AI 
	Agents -> The "Who"  and "what" (person, tools, tasks)
	Skills -> The "how" (task-specific, reusable instructions, resources)

	
------------------------------------------------------------
Presentacion  -> 
No recorrido extenso
mas importantes, las que el proyecto le interesa
Retos, como se solucionaron.

Respuesta a preguntas tecnicas, contrapreguntar , te doy algun ejemplo de esto o de otro
