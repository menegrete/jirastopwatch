# Spec Delta

## ADDED Requirements

### Requirement: Plugins follow the active Jira connection
The issue list facade and the Jira facade SHALL always refer to the active Jira connection. When the active connection changes, the host SHALL raise `IssueRemoved` for every issue of the previous connection and then `IssueAdded` for every issue of the new one, without reinitializing plugins.

#### Scenario: The user switches connection
- **WHEN** the user switches from a connection with two issues to one with three
- **THEN** subscribed plugins receive two `IssueRemoved` events followed by three `IssueAdded` events
- **AND** reading the issue list returns only the three issues of the new connection

#### Scenario: Jira call after a switch
- **WHEN** a plugin calls the Jira facade after the active connection changed
- **THEN** the request goes to the new connection with its credentials

#### Scenario: Jira call in flight during a switch
- **WHEN** the active connection changes while a plugin's Jira request is in progress
- **THEN** that request completes against the connection it started with
