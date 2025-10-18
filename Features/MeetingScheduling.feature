Feature: Meeting Scheduling
As a potential client
I want to schedule a meeting with TestDevlab
So that I can discuss my test automation needs

@meeting
Scenario: Successfully schedule a test automation meeting
	Given I am on the TestDevLab Test Automation service page
	When I click the "Book a meeting" button
	And I switch to the meeting scheduler tab
	And I select an active date and time
	And I fill the scheduling form with valid details:
		| Name     | Email                | Company      | TopicDescription                                         |
		| John Doe | john.doe@example.com | example Corp | Discussion on Playwright C# BDD framework implementation |
	And I click the "Schedule Event" button
	#Then I should see the meeting confirmation message