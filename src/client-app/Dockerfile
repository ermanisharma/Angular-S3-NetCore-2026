# Stage 1: Build the Angular app
FROM node:20-alpine AS build
WORKDIR /app

# Copy package files first to leverage Docker caching
COPY package*.json ./
RUN npm install

# Copy the rest of the source code and build
COPY . .
RUN npm run build --configuration=production

# Stage 2: Serve the app with Nginx
FROM nginx:alpine
# Copy built site from the build stage. Matches `outputPath` in angular.json
COPY --from=build /app/dist/client-app /usr/share/nginx/html

EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]