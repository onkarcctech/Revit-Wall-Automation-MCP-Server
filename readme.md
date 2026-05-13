# 🏗️ Revit Wall Automation MCP Server

**Author:** Onkar Dadas

A Python + .NET-based MCP server that connects Autodesk Revit with Claude AI and automatically creates wall elements inside Revit using natural language prompts.

---

# 📖 Project Overview

This project implements an MCP (Model Context Protocol) server named:

revit-wall-server

The server communicates with Claude Desktop and Autodesk Revit.

It exposes a tool named:

create_wall

Using this tool, users can type prompts like:

Create a wall of length 30000 and height 4000

The server parses the prompt, sends the wall parameters to Revit, and Revit automatically creates the wall in the active project.

---

# ⚙️ Technologies Used

| Technology | Purpose |
|------------|---------|
| Python | MCP server implementation |
| MCP SDK | Tool communication protocol |
| Autodesk Revit API | Create wall elements in Revit |
| C# (.NET) | Revit Add-in development |
| Newtonsoft.Json | JSON serialization |
| Claude Desktop | MCP client |
| Visual Studio | Build Revit plugin |

---

# 📂 Project Structure

```text
MCP_WALL/
│
├── server.py
├── wall.json
│
├── RevitWallPlugin/
│   ├── App.cs
│   ├── WallEventHandler.cs
│   └── RevitWallPlugin.addin
