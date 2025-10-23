// ===== FUNCIONALIDADES AVANZADAS =====
document.addEventListener('DOMContentLoaded', function() {
    initializeApp();
});

function initializeApp() {
    // Inicializar todas las funcionalidades
    initParticles();
    initAnimations();
    initInteractiveElements();
    initNotifications();
    initTaskCards();
    initFormEnhancements();
}

// ===== PARTÍCULAS DE FONDO =====
function initParticles() {
    const container = document.createElement('div');
    container.className = 'particles-container';
    document.body.appendChild(container);

    const colors = ['rgba(76, 201, 240, 0.3)', 'rgba(67, 97, 238, 0.3)', 'rgba(114, 9, 183, 0.3)'];
    
    for (let i = 0; i < 15; i++) {
        createParticle(container, colors);
    }
}

function createParticle(container, colors) {
    const particle = document.createElement('div');
    particle.className = 'particle';
    
    const size = Math.random() * 60 + 20;
    const color = colors[Math.floor(Math.random() * colors.length)];
    
    particle.style.width = `${size}px`;
    particle.style.height = `${size}px`;
    particle.style.background = color;
    particle.style.left = `${Math.random() * 100}vw`;
    particle.style.top = `${Math.random() * 100}vh`;
    particle.style.animationDelay = `${Math.random() * 5}s`;
    
    container.appendChild(particle);
}

// ===== ANIMACIONES AVANZADAS =====
function initAnimations() {
    // Animación de entrada para las cards
    const cards = document.querySelectorAll('.card');
    cards.forEach((card, index) => {
        card.style.opacity = '0';
        card.style.transform = 'translateY(50px)';
        
        setTimeout(() => {
            card.style.transition = 'all 0.6s cubic-bezier(0.4, 0, 0.2, 1)';
            card.style.opacity = '1';
            card.style.transform = 'translateY(0)';
        }, index * 100);
    });

    // Efecto de escritura para títulos
    const titles = document.querySelectorAll('h1, h2');
    titles.forEach(title => {
        const text = title.textContent;
        title.textContent = '';
        
        let i = 0;
        const typeWriter = () => {
            if (i < text.length) {
                title.textContent += text.charAt(i);
                i++;
                setTimeout(typeWriter, 50);
            }
        };
        
        // typeWriter(); // Descomenta si quieres el efecto de máquina de escribir
    });
}

// ===== ELEMENTOS INTERACTIVOS =====
function initInteractiveElements() {
    // Efecto hover mejorado para botones
    const buttons = document.querySelectorAll('.btn');
    buttons.forEach(btn => {
        btn.addEventListener('mouseenter', function(e) {
            const x = e.pageX - this.getBoundingClientRect().left;
            const y = e.pageY - this.getBoundingClientRect().top;
            
            const ripple = document.createElement('span');
            ripple.className = 'ripple-effect';
            ripple.style.left = x + 'px';
            ripple.style.top = y + 'px';
            
            this.appendChild(ripple);
            
            setTimeout(() => {
                ripple.remove();
            }, 600);
        });
    });

    // Tooltips personalizados
    const tooltipElements = document.querySelectorAll('[data-bs-toggle="tooltip"]');
    tooltipElements.forEach(el => {
        el.addEventListener('mouseenter', showCustomTooltip);
        el.addEventListener('mouseleave', hideCustomTooltip);
    });
}

// ===== NOTIFICACIONES MEJORADAS =====
function initNotifications() {
    // Auto-ocultar alertas con efecto
    const alerts = document.querySelectorAll('.alert');
    alerts.forEach(alert => {
        setTimeout(() => {
            if (alert.parentNode) {
                alert.style.transition = 'all 0.5s ease-in-out';
                alert.style.opacity = '0';
                alert.style.transform = 'translateX(100%)';
                
                setTimeout(() => {
                    if (alert.parentNode) {
                        alert.remove();
                    }
                }, 500);
            }
        }, 5000);
    });

    // Notificaciones toast personalizadas
    window.showToast = function(message, type = 'info') {
        const toast = document.createElement('div');
        toast.className = `custom-toast toast-${type}`;
        toast.innerHTML = `
            <div class="toast-content">
                <i class="fas fa-${getToastIcon(type)}"></i>
                <span>${message}</span>
            </div>
            <button class="toast-close">&times;</button>
        `;
        
        document.body.appendChild(toast);
        
        // Animación de entrada
        setTimeout(() => toast.classList.add('show'), 100);
        
        // Auto-remover
        setTimeout(() => {
            toast.classList.remove('show');
            setTimeout(() => toast.remove(), 300);
        }, 4000);
        
        // Cerrar manualmente
        toast.querySelector('.toast-close').addEventListener('click', () => {
            toast.classList.remove('show');
            setTimeout(() => toast.remove(), 300);
        });
    };
}

function getToastIcon(type) {
    const icons = {
        'success': 'check-circle',
        'error': 'exclamation-circle',
        'warning': 'exclamation-triangle',
        'info': 'info-circle'
    };
    return icons[type] || 'info-circle';
}

// ===== TARJETAS DE TAREAS INTERACTIVAS =====
function initTaskCards() {
    const taskCards = document.querySelectorAll('.task-card');
    
    taskCards.forEach(card => {
        // Efecto de tilt en mousemove
        card.addEventListener('mousemove', function(e) {
            const rect = this.getBoundingClientRect();
            const x = e.clientX - rect.left;
            const y = e.clientY - rect.top;
            
            const centerX = rect.width / 2;
            const centerY = rect.height / 2;
            
            const angleY = (x - centerX) / 25;
            const angleX = (centerY - y) / 25;
            
            this.style.transform = `perspective(1000px) rotateX(${angleX}deg) rotateY(${angleY}deg) scale(1.05)`;
        });
        
        card.addEventListener('mouseleave', function() {
            this.style.transform = 'perspective(1000px) rotateX(0) rotateY(0) scale(1)';
        });
        
        // Click para expandir detalles
        card.addEventListener('click', function(e) {
            if (!e.target.closest('.btn')) {
                this.classList.toggle('expanded');
            }
        });
    });
}

// ===== MEJORAS DE FORMULARIOS =====
function initFormEnhancements() {
    const formInputs = document.querySelectorAll('.form-control, .form-select');
    
    formInputs.forEach(input => {
        // Efecto de focus mejorado
        input.addEventListener('focus', function() {
            this.parentElement.classList.add('focused');
        });
        
        input.addEventListener('blur', function() {
            if (!this.value) {
                this.parentElement.classList.remove('focused');
            }
        });
        
        // Validación en tiempo real
        input.addEventListener('input', function() {
            this.style.borderColor = this.checkValidity() ? '#4cc9f0' : '#f72585';
        });
    });
    
    // Contador de caracteres para textareas
    const textareas = document.querySelectorAll('textarea[data-max-length]');
    textareas.forEach(textarea => {
        const maxLength = textarea.getAttribute('data-max-length');
        const counter = document.createElement('div');
        counter.className = 'char-counter';
        counter.style.fontSize = '0.8rem';
        counter.style.color = '#6c757d';
        counter.style.textAlign = 'right';
        counter.style.marginTop = '0.5rem';
        
        textarea.parentNode.appendChild(counter);
        
        textarea.addEventListener('input', function() {
            const remaining = maxLength - this.value.length;
            counter.textContent = `${remaining} caracteres restantes`;
            counter.style.color = remaining < 50 ? '#f72585' : '#6c757d';
        });
        
        // Disparar evento input para valor inicial
        textarea.dispatchEvent(new Event('input'));
    });
}

// ===== FUNCIONES UTILITARIAS =====
function debounce(func, wait) {
    let timeout;
    return function executedFunction(...args) {
        const later = () => {
            clearTimeout(timeout);
            func(...args);
        };
        clearTimeout(timeout);
        timeout = setTimeout(later, wait);
    };
}

function getRandomColor() {
    const colors = ['#4361ee', '#7209b7', '#4cc9f0', '#f72585', '#f8961e'];
    return colors[Math.floor(Math.random() * colors.length)];
}

// ===== SERVICE WORKER PARA CACHÉ (opcional) =====
if ('serviceWorker' in navigator) {
    window.addEventListener('load', function() {
        navigator.serviceWorker.register('/sw.js').then(function(registration) {
            console.log('ServiceWorker registration successful');
        }, function(err) {
            console.log('ServiceWorker registration failed: ', err);
        });
    });
}

// ===== MODO OSCURO (opcional) =====
function toggleDarkMode() {
    document.body.classList.toggle('dark-mode');
    localStorage.setItem('darkMode', document.body.classList.contains('dark-mode'));
}

// Verificar preferencia guardada
if (localStorage.getItem('darkMode') === 'true') {
    document.body.classList.add('dark-mode');
}

// ===== CARGAR MÁS TAREAS (infinite scroll) =====
let isLoading = false;
window.addEventListener('scroll', debounce(function() {
    if (window.innerHeight + window.scrollY >= document.body.offsetHeight - 500 && !isLoading) {
        loadMoreTasks();
    }
}, 100));

function loadMoreTasks() {
    if (isLoading) return;
    
    isLoading = true;
    
    // Simular carga de más tareas
    setTimeout(() => {
        
        console.log('Cargando más tareas...');
        isLoading = false;
    }, 1000);
}

// ===== BUSQUEDA EN TIEMPO REAL =====
const searchInput = document.querySelector('input[type="search"]');
if (searchInput) {
    searchInput.addEventListener('input', debounce(function(e) {
        const searchTerm = e.target.value.toLowerCase();
        const tasks = document.querySelectorAll('.task-card');
        
        tasks.forEach(task => {
            const text = task.textContent.toLowerCase();
            task.style.display = text.includes(searchTerm) ? 'block' : 'none';
        });
    }, 300));
}

// ===== DRAG AND DROP PARA TAREAS =====
function initDragAndDrop() {
    const tasks = document.querySelectorAll('.task-card');
    
    tasks.forEach(task => {
        task.setAttribute('draggable', 'true');
        
        task.addEventListener('dragstart', function(e) {
            e.dataTransfer.setData('text/plain', this.id);
            this.classList.add('dragging');
        });
        
        task.addEventListener('dragend', function() {
            this.classList.remove('dragging');
        });
    });
    
    const columns = document.querySelectorAll('.task-column');
    columns.forEach(column => {
        column.addEventListener('dragover', function(e) {
            e.preventDefault();
            this.classList.add('drag-over');
        });
        
        column.addEventListener('dragleave', function() {
            this.classList.remove('drag-over');
        });
        
        column.addEventListener('drop', function(e) {
            e.preventDefault();
            this.classList.remove('drag-over');
            
            const taskId = e.dataTransfer.getData('text/plain');
            const task = document.getElementById(taskId);
            
            if (task) {
                this.appendChild(task);
                
            }
        });
    });
}

// Inicializar drag and drop si existe la funcionalidad
if (document.querySelector('.task-column')) {
    initDragAndDrop();
}

console.log('🚀 Sistema de Gestión de Tareas - JavaScript cargado correctamente');