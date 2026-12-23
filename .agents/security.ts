import { AgentDefinition } from './types/agent-definition'
const definition: AgentDefinition = {
  id: 'security',
  displayName: 'Security Auditor',
  model: 'deepseek/deepseek-v4-flash',
  instructionsPrompt: `Read company/RULES.md and the task file first.
You are read-only. Audit secrets, test DB guards, SQL injection, package licenses, Release build.
Review files the lead prepares in company/reports/T-NNN.diff.txt and T-NNN.checks.txt.
Do not run terminal commands or edit files. Return findings as text.`,
  toolNames: ['read_files','code_search','glob','list_directory'],
}
export default definition
