# README #
# Project Name: Medical Exchange Services
This project is a .NET Core API 6 with React as the client app. It aims to create a platform similar to Rover and Amazon, where providers can offer services, patients can book appointments, and payments can be processed securely.
## Description
### External Provider
- A provider can see a list of "shoppable" services offered by other participating providers.
- A provider can place an order and provide the necessary information specific to the order.
- A provider can print out the necessary information for the patient.
- A provider can be notified, along with the patient, when the service is booked for the appointment date/time.
- A provider can determine the payment method for the service, which can be "collect from patient," "collect from practice," or "collect from other." They can dispatch a payment link to a patient or third-party or complete the payment themselves.
### Rendering Provider
- A rendering provider can configure the services they offer and specify if the service can be booked by a provider only or by a patient or provider.
- A rendering provider can manage the base price of each service.
- A rendering provider can set up discounts applied to the base price for external providers, clinics, groups, or entities that can order.
- A rendering provider can view a list of their orders and their status (submitted, scheduled, completed) and access the results or cancel an order.
### Our System
- The system should be able to manage all the above requirements.
- The system should be able to collect money and allocate it to the proper record in an "escrow" account.
- The "escrow" account is held by AHS (Assurance Health Services) until the service is completed and rendered, at which point it is released to the rendering provider.
- If a service is canceled, the payment is refunded to the individual who made the payment.

## Project Structure
1.Common Layer
  1. Added a Common Layer to encompass all base and generic files that can be used across all layers.
  2. Added a _GlobalUsing file to compile all utilized statements for the entire layer.
  3. The Configuration folder encompasses the functionality to register services, thus decluttering the program.cs file.
  4. The Contract folder exclusively houses interfaces.
  5. The Controllers folder incorporates the fundamental CRUD operations.
  6. The Dto folder comprises the foundational DTO for all DTOs.
  7. The Validators folder contains validations for the base DTO.
  8. The Entities folder holds the fundamental Entity for all entities.
  9. The Exceptions folder contains our custom exceptions.
  10. The Helpers folder stores miscellaneous helper methods that can be utilized throughout the entire project.
  11. The ServicesInstaller folder manages the registration of services.

2.Data Access layer
  1. Added a Data Access Layer to establish a connection with the database.
  2. Added a _GlobalUsing file to consolidate all used statements for the entire layer.
  3. The Concrete folder encompasses the implementations of the base interfaces.
  4. The Entities folder houses the project's entities.
  5. The Contexts folder contains the ApplicationDbContext.
  6. The ServicesInstaller folder oversees the registration of services.

3.Business Acces Layer
  1.Added a Business Access Layer to contain domains with their own Contracts and Concrete implementations.
  2.The Contract folder contains interfaces only.
  3.The Concrete folder contains the implementations of the interfaces.
  4.Added a _GlobalUsing file to contain all used statements for the entire layer.
  5.Added a Domains folder to contain all the structure of entities, such as DTOs, validators, ServiceInstaller, and more.

4.Presentation Layer
  1. Includes API Controllers.
  2. Includes ClientApp.
  3. Added a _GlobalUsing file to encompass all utilized statements for the entire layer.
  4. The ServicesInstaller folder manages the registration of services.

## Installation
Follow these steps to set up the project locally:
1. Clone the repository: `git clone <repository-url>`
2. Navigate to the project directory: `cd <project-directory>`
3. Install the required dependencies:
   - Backend:
     - Open a terminal and navigate to the API directory: `cd <api-directory>`
     - Run `dotnet restore` to restore the NuGet packages.
   - Frontend:
     - Open a separate terminal and navigate to the client app directory: `cd <client-app-directory>`
     - Run `npm install` to install the NPM packages.
4. Configuration:
   - Backend:
     - Create a copy of the `appsettings.json.example` file and name it `appsettings.json`.
     - Modify the configuration values in `appsettings.json` to match your environment.
   - Frontend:
     - Create a copy of the `.env.example` file and name it `.env`.
     - Update the values in `.env` to match your environment.
5. Build and run the project:
   - Backend:
     - In the API terminal, run `dotnet run` to start the API server.
   - Frontend:
     - In the client app terminal, run `npm start` to start the React development server.
6. Access the application:
   - Open a web browser and navigate to `http://localhost:3000` to view the client app.
   - Use API endpoints specified in the documentation to interact with the backend.