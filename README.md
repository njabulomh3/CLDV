# Azure Functions: Queue Trigger → Table Storage (Microsoft Tutorial Style)

This project implements an **Azure Function** triggered by messages added to an **Azure Storage Queue**, and writes data to **Azure Table Storage**. It follows the tutorial patterns from Microsoft Docs.

---

## 📚 References

- Create a function triggered by Azure Queue storage (Microsoft) :contentReference[oaicite:1]{index=1}  
- Azure Queue storage trigger and bindings for Azure Functions :contentReference[oaicite:2]{index=2}  
- Azure Tables bindings for Azure Functions :contentReference[oaicite:3]{index=3}  

---

## 🏗️ Architecture & Flow

1. A new message is added to the **storage queue** (e.g., “productqueue”).  
2. The **QueueTrigger function** fires automatically when the message arrives.  
3. The function deserializes the message (e.g. JSON) into a POCO entity.  
4. The function connects to **Azure Table Storage** and writes or updates the entity (via output binding or SDK).  
5. (Optional) Use Table input/output bindings to simplify code.  

---

## 🔧 Setup & Run Instructions

1. **Prerequisites**  
   - An Azure Subscription  
   - A Storage Account supporting Queues & Tables  
   - .NET SDK (matching your function’s target)  
   - Azure Functions Core Tools (if running locally)  

2. **Create the Function App** (via portal or CLI)  
   - Choose runtime stack (e.g. .NET, isolated worker)  
   - Use or create a Storage Account in the same region :contentReference[oaicite:4]{index=4}  

3. **Add a Queue-triggered function**  
   - Use template “Azure Queue Storage trigger”  
   - Provide name, queue name (e.g. `productqueue`), connection setting (e.g. `AzureWebJobsStorage`) :contentReference[oaicite:5]{index=5}  

4. **Integrate Table Storage binding or SDK**  
   - Add `Microsoft.Azure.WebJobs.Extensions.Tables` package if using table bindings :contentReference[oaicite:6]{index=6}  
   - Configure function to output to table (via binding or in code via `TableClient`)  

5. **Local development**  
   - Set `local.settings.json` with your `AzureWebJobsStorage` connection string  
   - Run `func start` or debug in your IDE  

6. **Deploy to Azure**  
   - Push to Azure via Git, CLI, or from IDE  
   - Ensure application settings include your storage connection or identity settings  

7. **Test**  
   - Submit a test message to the queue  
   - Verify that the function runs and writes the expected entity to the table  

---

## 🧩 Example Function Signature

```csharp
[Function("QueueToTableFunction")]
public async Task RunAsync(
    [QueueTrigger("productqueue", Connection = "AzureWebJobsStorage")] string queueMessage,
    FunctionContext context)
{
    // Deserialize message, connect to table, write entity
}
