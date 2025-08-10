// Need to add package - dotnet add package Azure.Messaging.EventGrid
// https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/eventgrid/Azure.Messaging.EventGrid/samples/Sample1_PublishEventsToTopic.md

using Azure;
using Azure.Messaging.EventGrid;
using SendEvents;

List<Order> orders=new List<Order>();
orders.Add(new Order {Id=1,CourseName="AZ-204 Developer",Price=10.99m});
orders.Add(new Order {Id=2,CourseName="AZ-104 Azure Administrator",Price=11.99m});
orders.Add(new Order {Id=3,CourseName="Programming in C#",Price=12.99m});

string topicEndpoint ="https://<your-topic-name>.eventgrid.azure.net/api/events";
string accessKey="<your-access-key>";

EventGridPublisherClient client = new EventGridPublisherClient(
    new Uri(topicEndpoint),
    new AzureKeyCredential(accessKey));

string subject="Adding new order";
string eventType="app.neworder";

List<EventGridEvent> eventsList = new List<EventGridEvent>();
foreach(Order order in orders)
{
    eventsList.Add(new EventGridEvent(
        subject,
        eventType,
        "1.0",
        order
    ));
}

await client.SendEventsAsync(eventsList);
Console.WriteLine("Events Sent");