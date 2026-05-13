from mcp.server.fastmcp import FastMCP
import json

mcp = FastMCP("RevitWallCreator")

JSON_PATH = r"C:\Users\onkar\source\repos\RevitWallPlugin\RevitWallPlugin\MCP_Wall\wall.json"

@mcp.tool()
def create_wall(length: int, height: int):

    data = {
        "length": length,
        "height": height,
        "processed": False
    }

    try:
        with open(JSON_PATH, "w") as f:
            json.dump(data, f)

        return "Wall JSON updated successfully"

    except Exception as e:
        return f"Error writing file: {str(e)}"

if __name__ == "__main__":
    mcp.run()
