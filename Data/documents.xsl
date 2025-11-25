<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0"
  xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>

  <xsl:template match="/">
    <html>
      <head>
        <meta charset="utf-8" />
        <title>Electronic faculty archive</title>
        <style>
          body {
            font-family: Arial, sans-serif;
            background-color: #121212;
            color: #f5f5f5;
          }
          h1 {
            text-align: center;
            margin-top: 20px;
          }
          table {
            border-collapse: collapse;
            margin: 20px auto;
            min-width: 900px;
            background-color: #1e1e1e;
          }
          th, td {
            border: 1px solid #555;
            padding: 8px 10px;
            text-align: left;
          }
          th {
            background-color: #5b4fff;
          }
          tr:nth-child(even) td {
            background-color: #181818;
          }
        </style>
      </head>
      <body>
        <h1>Electronic faculty archive</h1>
        <table>
          <tr>
            <th>Id</th>
            <th>Title</th>
            <th>Author</th>
            <th>Faculty</th>
            <th>Type</th>
            <th>Created</th>
          </tr>
          <xsl:for-each select="archive/document">
            <tr>
              <td><xsl:value-of select="@id" /></td>
              <td><xsl:value-of select="@title" /></td>
              <td><xsl:value-of select="@author" /></td>
              <td><xsl:value-of select="@faculty" /></td>
              <td><xsl:value-of select="@type" /></td>
              <td><xsl:value-of select="@created" /></td>
            </tr>
          </xsl:for-each>
        </table>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
