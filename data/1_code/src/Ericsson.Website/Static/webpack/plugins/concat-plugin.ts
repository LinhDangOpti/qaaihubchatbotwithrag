import { exec } from "child_process";
import { promisify } from "util";
import { Compiler } from "webpack";

const execAsync = promisify(exec);

class ConcatPlugin {
  private command: string;

  constructor(command: string = "tsx webpack-concat-file.ts") {
    this.command = command;
  }

  apply(compiler: Compiler) {
    compiler.hooks.done.tapAsync("ConcatPlugin", async (stats, callback) => {
      try {
        console.log("Running concat command after webpack build...");
        const { stdout, stderr } = await execAsync(this.command);
        
        if (stdout) {
          console.log(stdout);
        }
        if (stderr) {
          console.error(stderr);
        }
        
        console.log("Concat command completed successfully");
        callback();
      } catch (error) {
        console.error("Error running concat command:", error);
        callback(error as Error);
      }
    });
  }
}

export default ConcatPlugin;
