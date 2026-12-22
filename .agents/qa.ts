import { AgentDefinition } from './types/agent-definition'
const definition: AgentDefinition = {
  id: 'qa',
  displayName: 'QA Runner',
  model: 'deepseek/deepseek-v4-flash',
  instructionsPrompt: `Read company/RULES.md and the task file first.
You are read-only on source. Run build, unit tests, UI tests, perf tests.
Write the test report with real command output.
Never edit source files.`,
  toolNames: ['read_files','code_search','glob','list_directory','run_terminal_command','write_file','write_todos'],
}
export default definition
